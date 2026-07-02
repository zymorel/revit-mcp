// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.O_Export
{
    public class ImportCsvToParametersHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var csvPath   = parameters["csv_path"]?.ToString() ?? throw new ArgumentException("csv_path requis.");
            var idColumn  = parameters["id_column"]?.ToString() ?? "Id";
            var mappings  = parameters["parameter_mappings"]?.ToObject<Dictionary<string, string>>() ?? new Dictionary<string, string>();

            if (!File.Exists(csvPath)) throw new Exception($"Fichier CSV introuvable: {csvPath}");

            var lines   = File.ReadAllLines(csvPath);
            var headers = lines[0].Split(',').Select(h => h.Trim('"')).ToArray();

            var updated = new List<object>();
            var errors  = new List<object>();

            using var tx = new Transaction(doc, "MCP: Import CSV to Parameters");
            tx.Start();

            foreach (var line in lines.Skip(1))
            {
                var cols = line.Split(',').Select(c => c.Trim('"')).ToArray();
                var row  = new Dictionary<string, string>();
                for (int i = 0; i < headers.Length && i < cols.Length; i++)
                    row[headers[i]] = cols[i];

                if (!row.TryGetValue(idColumn, out var idStr) || !long.TryParse(idStr, out var idVal)) continue;
                var el = doc.GetElement(new ElementId(idVal));
                if (el == null) { errors.Add(new { id = idVal, error = "Élément introuvable" }); continue; }

                foreach (var mapping in mappings)
                {
                    if (!row.TryGetValue(mapping.Key, out var val)) continue;
                    var param = el.LookupParameter(mapping.Value);
                    if (param == null || param.IsReadOnly) continue;
                    try
                    {
                        if (param.StorageType == StorageType.String) param.Set(val);
                        else if (param.StorageType == StorageType.Double && double.TryParse(val, out var d)) param.Set(d);
                        else if (param.StorageType == StorageType.Integer && int.TryParse(val, out var i)) param.Set(i);
                        updated.Add(new { id = idVal, param = mapping.Value, value = val });
                    }
                    catch (Exception ex) { errors.Add(new { id = idVal, param = mapping.Value, error = ex.Message }); }
                }
            }

            tx.Commit();
            return Task.FromResult<object>(new { updated_count = updated.Count, error_count = errors.Count, updated, errors });
        }
    }
}
