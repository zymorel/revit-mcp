// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.S_Extra
{
    /// <summary>Helpers partagés du groupe S.</summary>
    internal static class SHelpers
    {
        public static BuiltInCategory CategoryFromString(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("category requis.");
            if (Enum.TryParse<BuiltInCategory>(name, true, out var bic)) return bic;
            if (Enum.TryParse<BuiltInCategory>("OST_" + name, true, out var bic2)) return bic2;
            // mapping conviviale FR/EN
            var map = new Dictionary<string, BuiltInCategory>(StringComparer.OrdinalIgnoreCase)
            {
                {"walls", BuiltInCategory.OST_Walls}, {"murs", BuiltInCategory.OST_Walls},
                {"doors", BuiltInCategory.OST_Doors}, {"portes", BuiltInCategory.OST_Doors},
                {"windows", BuiltInCategory.OST_Windows}, {"fenetres", BuiltInCategory.OST_Windows},
                {"floors", BuiltInCategory.OST_Floors}, {"sols", BuiltInCategory.OST_Floors},
                {"rooms", BuiltInCategory.OST_Rooms}, {"pieces", BuiltInCategory.OST_Rooms},
                {"columns", BuiltInCategory.OST_Columns}, {"poteaux", BuiltInCategory.OST_StructuralColumns},
                {"furniture", BuiltInCategory.OST_Furniture}, {"mobilier", BuiltInCategory.OST_Furniture},
                {"generic", BuiltInCategory.OST_GenericModel}, {"genericmodel", BuiltInCategory.OST_GenericModel},
                {"structuralframing", BuiltInCategory.OST_StructuralFraming}, {"ossature", BuiltInCategory.OST_StructuralFraming},
            };
            if (map.TryGetValue(name, out var m)) return m;
            throw new ArgumentException($"Catégorie inconnue : '{name}'. Utiliser un nom BuiltInCategory (ex: OST_Doors) ou Walls/Doors/Rooms…");
        }
    }

    // ---------------------------------------------------------------------
    public class CheckModelHealthHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject p, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            int warnings = doc.GetWarnings().Count;
            int imports  = new FilteredElementCollector(doc).OfClass(typeof(ImportInstance)).GetElementCount();
            int groups   = new FilteredElementCollector(doc).OfClass(typeof(Group)).GetElementCount();
            int designOpts = new FilteredElementCollector(doc).OfClass(typeof(DesignOption)).GetElementCount();
            int totalEl  = new FilteredElementCollector(doc).WhereElementIsNotElementType().GetElementCount();

            var curves   = new FilteredElementCollector(doc).OfClass(typeof(CurveElement)).Cast<CurveElement>().ToList();
            int detailLines = curves.Count(c => c.ViewSpecific);
            int modelLines  = curves.Count(c => !c.ViewSpecific);

            // Pièces non placées (sans surface)
            var rooms = new FilteredElementCollector(doc).OfClass(typeof(SpatialElement)).Cast<SpatialElement>()
                        .Where(s => s is Room).ToList();
            int roomsUnplaced = rooms.Count(r => r.Area <= 1e-6 || r.Location == null);

            // Familles / symboles inutilisés
            var usedTypeIds = new HashSet<ElementId>(
                new FilteredElementCollector(doc).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>()
                    .Select(fi => fi.GetTypeId()));
            int unusedSymbols = new FilteredElementCollector(doc).OfClass(typeof(FamilySymbol))
                                .Cast<FamilySymbol>().Count(s => !usedTypeIds.Contains(s.Id));

            int views  = new FilteredElementCollector(doc).OfClass(typeof(View)).Cast<View>().Count(v => !v.IsTemplate);
            int sheets = new FilteredElementCollector(doc).OfClass(typeof(ViewSheet)).GetElementCount();

            var report = new
            {
                status = "ok",
                warnings,
                imported_cad = imports,
                groups,
                design_options = designOpts,
                detail_lines = detailLines,
                model_lines = modelLines,
                rooms_total = rooms.Count,
                rooms_unplaced = roomsUnplaced,
                unused_family_symbols = unusedSymbols,
                views,
                sheets,
                elements_total = totalEl,
                health_flags = new List<string>()
                    .Concat(warnings > 50 ? new[] { $"{warnings} avertissements (élevé)" } : Array.Empty<string>())
                    .Concat(roomsUnplaced > 0 ? new[] { $"{roomsUnplaced} pièce(s) non placée(s)" } : Array.Empty<string>())
                    .Concat(unusedSymbols > 0 ? new[] { $"{unusedSymbols} type(s) de famille inutilisé(s) — purgeables" } : Array.Empty<string>())
                    .Concat(imports > 0 ? new[] { $"{imports} import/lien CAO" } : Array.Empty<string>())
                    .ToList()
            };
            return Task.FromResult<object>(report);
        }
    }

    // ---------------------------------------------------------------------
    public class AuditFamiliesHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject p, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            // Comptage des instances par famille
            var instByFam = new Dictionary<long, int>();
            foreach (var fi in new FilteredElementCollector(doc).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>())
            {
                var sym = fi.Symbol;
                if (sym?.Family == null) continue;
                long fid = sym.Family.Id.Value;
                instByFam[fid] = instByFam.TryGetValue(fid, out var c) ? c + 1 : 1;
            }

            var families = new FilteredElementCollector(doc).OfClass(typeof(Family)).Cast<Family>()
                .Select(f => new
                {
                    id = f.Id.Value,
                    name = f.Name,
                    category = f.FamilyCategory?.Name ?? "(?)",
                    type_count = f.GetFamilySymbolIds().Count,
                    instance_count = instByFam.TryGetValue(f.Id.Value, out var c) ? c : 0,
                    editable = f.IsEditable
                })
                .OrderByDescending(x => x.instance_count)
                .ToList();

            return Task.FromResult<object>(new
            {
                status = "ok",
                family_count = families.Count,
                unused = families.Count(f => f.instance_count == 0),
                families
            });
        }
    }

    // ---------------------------------------------------------------------
    public class FindUntaggedElementsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject p, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");
            var bic = SHelpers.CategoryFromString(p["category"]?.ToString());
            bool activeViewOnly = p["active_view_only"]?.Value<bool>() ?? false;

            // Ensemble des éléments déjà étiquetés
            var tagged = new HashSet<long>();
            foreach (var t in new FilteredElementCollector(doc).OfClass(typeof(IndependentTag)).Cast<IndependentTag>())
            {
                try { foreach (var id in t.GetTaggedLocalElementIds()) tagged.Add(id.Value); } catch { }
            }
            foreach (var rt in new FilteredElementCollector(doc).OfClass(typeof(SpatialElementTag)).Cast<SpatialElementTag>())
            {
                try
                {
                    if (rt is RoomTag rtag && rtag.Room != null) tagged.Add(rtag.Room.Id.Value);
                    else if (rt is AreaTag atag && atag.Area != null) tagged.Add(atag.Area.Id.Value);
                }
                catch { }
            }

            var col = activeViewOnly && doc.ActiveView != null
                ? new FilteredElementCollector(doc, doc.ActiveView.Id)
                : new FilteredElementCollector(doc);
            var elems = col.OfCategory(bic).WhereElementIsNotElementType().ToElements();

            var untagged = elems.Where(e => !tagged.Contains(e.Id.Value))
                .Select(e => new { id = e.Id.Value, name = e.Name }).ToList();

            return Task.FromResult<object>(new
            {
                status = "ok",
                category = bic.ToString(),
                total = elems.Count,
                untagged_count = untagged.Count,
                untagged
            });
        }
    }

    // ---------------------------------------------------------------------
    public class PurgeUnusedHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject p, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");
            bool dryRun = p["dry_run"]?.Value<bool>() ?? true;

            var usedTypeIds = new HashSet<ElementId>(
                new FilteredElementCollector(doc).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>()
                    .Select(fi => fi.GetTypeId()));

            var unusedSymbols = new FilteredElementCollector(doc).OfClass(typeof(FamilySymbol))
                .Cast<FamilySymbol>().Where(s => !usedTypeIds.Contains(s.Id)).ToList();

            var preview = unusedSymbols.Select(s => new { id = s.Id.Value, name = s.Family?.Name + " : " + s.Name }).ToList();

            int deleted = 0;
            if (!dryRun && unusedSymbols.Count > 0)
            {
                using var tx = new Transaction(doc, "MCP: Purge unused");
                tx.Start();
                var fho = tx.GetFailureHandlingOptions();
                fho.SetForcedModalHandling(false);
                tx.SetFailureHandlingOptions(fho);
                foreach (var s in unusedSymbols)
                {
                    try { if (doc.Delete(s.Id).Count > 0) deleted++; } catch { }
                }
                tx.Commit();
            }

            return Task.FromResult<object>(new
            {
                status = "ok",
                dry_run = dryRun,
                purgeable_symbols = unusedSymbols.Count,
                deleted,
                preview = dryRun ? preview : null
            });
        }
    }
}
