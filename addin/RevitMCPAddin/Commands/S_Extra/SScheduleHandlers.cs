// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using ClosedXML.Excel;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.S_Extra
{
    internal static class SParam
    {
        public static string Read(Parameter prm)
        {
            if (prm == null) return "";
            try
            {
                switch (prm.StorageType)
                {
                    case StorageType.String:  return prm.AsString() ?? "";
                    case StorageType.Integer: return prm.AsValueString() ?? prm.AsInteger().ToString();
                    case StorageType.Double:  return prm.AsValueString() ?? prm.AsDouble().ToString();
                    case StorageType.ElementId:
                        var v = prm.AsValueString();
                        return v ?? prm.AsElementId().Value.ToString();
                    default: return prm.AsValueString() ?? "";
                }
            }
            catch { return ""; }
        }

        public static bool Write(Parameter prm, string text)
        {
            if (prm == null || prm.IsReadOnly) return false;
            try
            {
                switch (prm.StorageType)
                {
                    case StorageType.String:  return prm.Set(text);
                    case StorageType.Integer:
                        if (int.TryParse(text, out var iv)) return prm.Set(iv);
                        return prm.SetValueString(text);
                    case StorageType.Double:
                        try { return prm.SetValueString(text); }
                        catch { if (double.TryParse(text, out var dv)) return prm.Set(dv); return false; }
                    default: return false;
                }
            }
            catch { return false; }
        }
    }

    // ---------------------------------------------------------------------
    public class CreateScheduleHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject p, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");
            var bic = SHelpers.CategoryFromString(p["category"]?.ToString());
            var name = p["name"]?.ToString();
            var wanted = (p["fields"] as JArray)?.Select(t => t.ToString()).ToList() ?? new List<string>();

            long sid; string sname; var added = new List<string>();
            using (var tx = new Transaction(doc, "MCP: Create Schedule"))
            {
                tx.Start();
                var vs = ViewSchedule.CreateSchedule(doc, new ElementId(bic));
                if (!string.IsNullOrWhiteSpace(name)) { try { vs.Name = name; } catch { } }
                var def = vs.Definition;
                var schedulable = def.GetSchedulableFields()
                    .Where(sf => sf.FieldType == ScheduleFieldType.Instance || sf.FieldType == ScheduleFieldType.ViewBased || sf.FieldType == ScheduleFieldType.Count)
                    .ToList();

                if (wanted.Count > 0)
                {
                    foreach (var w in wanted)
                    {
                        var sf = schedulable.FirstOrDefault(s => string.Equals(s.GetName(doc), w, StringComparison.OrdinalIgnoreCase));
                        if (sf != null) { try { def.AddField(sf); added.Add(w); } catch { } }
                    }
                }
                else
                {
                    foreach (var sf in schedulable.Take(8))
                    {
                        try { def.AddField(sf); added.Add(sf.GetName(doc)); } catch { }
                    }
                }
                sid = vs.Id.Value; sname = vs.Name;
                tx.Commit();
            }
            return Task.FromResult<object>(new { status = "ok", schedule_id = sid, name = sname, fields = added });
        }
    }

    // ---------------------------------------------------------------------
    public class ExportToExcelHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject p, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");
            var bic = SHelpers.CategoryFromString(p["category"]?.ToString());
            var path = p["file_path"]?.ToString() ?? throw new ArgumentException("file_path requis (.xlsx).");
            var prms = (p["parameters"] as JArray)?.Select(t => t.ToString()).ToList() ?? new List<string>();

            var elems = new FilteredElementCollector(doc).OfCategory(bic).WhereElementIsNotElementType().ToElements();

            var headers = new List<string> { "Id", "Nom", "Categorie", "Famille", "Type" };
            headers.AddRange(prms);

            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Export");
                for (int c = 0; c < headers.Count; c++) ws.Cell(1, c + 1).Value = headers[c];
                int row = 2;
                foreach (var e in elems)
                {
                    ws.Cell(row, 1).Value = e.Id.Value;
                    ws.Cell(row, 2).Value = e.Name ?? "";
                    ws.Cell(row, 3).Value = e.Category?.Name ?? "";
                    var fi = e as FamilyInstance;
                    ws.Cell(row, 4).Value = fi?.Symbol?.Family?.Name ?? "";
                    ws.Cell(row, 5).Value = (doc.GetElement(e.GetTypeId()) as ElementType)?.Name ?? "";
                    for (int c = 0; c < prms.Count; c++)
                        ws.Cell(row, 6 + c).Value = SParam.Read(e.LookupParameter(prms[c]));
                    row++;
                }
                ws.SheetView.FreezeRows(1);
                ws.Columns().AdjustToContents();
                var dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                wb.SaveAs(path);
            }
            return Task.FromResult<object>(new { status = "ok", file = path, rows = elems.Count, columns = headers });
        }
    }

    // ---------------------------------------------------------------------
    public class ImportFromExcelHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject p, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");
            var path = p["file_path"]?.ToString() ?? throw new ArgumentException("file_path requis (.xlsx).");
            if (!File.Exists(path)) throw new Exception($"Fichier introuvable : {path}");
            var idCol = p["id_column"]?.ToString() ?? "Id";

            // Lecture en mémoire
            var rows = new List<Dictionary<string, string>>();
            var headers = new List<string>();
            using (var wb = new XLWorkbook(path))
            {
                var ws = wb.Worksheet(1);
                var used = ws.RangeUsed();
                if (used == null) return Task.FromResult<object>(new { status = "ok", updated = 0, note = "feuille vide" });
                var rws = used.RowsUsed().ToList();
                foreach (var h in rws[0].Cells()) headers.Add(h.GetString());
                for (int i = 1; i < rws.Count; i++)
                {
                    var dict = new Dictionary<string, string>();
                    var cells = rws[i].Cells(1, headers.Count).ToList();
                    for (int c = 0; c < headers.Count; c++)
                        dict[headers[c]] = c < cells.Count ? cells[c].GetString() : "";
                    rows.Add(dict);
                }
            }
            if (!headers.Contains(idCol)) throw new Exception($"Colonne identifiant '{idCol}' absente. Colonnes : {string.Join(", ", headers)}");

            var settable = headers.Where(h => h != idCol && h != "Categorie" && h != "Famille" && h != "Type").ToList();
            int updated = 0, paramsSet = 0;
            using (var tx = new Transaction(doc, "MCP: Import from Excel"))
            {
                tx.Start();
                var fho = tx.GetFailureHandlingOptions(); fho.SetForcedModalHandling(false); tx.SetFailureHandlingOptions(fho);
                foreach (var r in rows)
                {
                    if (!long.TryParse(r[idCol], out var eid)) continue;
                    var el = doc.GetElement(new ElementId(eid));
                    if (el == null) continue;
                    bool any = false;
                    foreach (var col in settable)
                    {
                        if (col == "Nom") { try { if (!string.IsNullOrEmpty(r[col])) { el.Name = r[col]; any = true; paramsSet++; } } catch { } continue; }
                        var prm = el.LookupParameter(col);
                        if (prm != null && SParam.Write(prm, r[col])) { any = true; paramsSet++; }
                    }
                    if (any) updated++;
                }
                tx.Commit();
            }
            return Task.FromResult<object>(new { status = "ok", rows = rows.Count, elements_updated = updated, parameters_set = paramsSet, columns_used = settable });
        }
    }
}
