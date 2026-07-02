// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.L_Clash
{
    public class RunInterferenceCheckHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var setACats = parameters["set_a"]?.ToObject<List<string>>() ?? new List<string> { "Walls" };
            var setBCats = parameters["set_b"]?.ToObject<List<string>>() ?? new List<string> { "Ducts" };

            var setA = CollectByCategories(doc, setACats);
            var setB = CollectByCategories(doc, setBCats);

            var clashes = new List<object>();

            // Vérification d'interférences via bounding box overlap
            foreach (var elA in setA)
            {
                var bbA = elA.get_BoundingBox(null);
                if (bbA == null) continue;

                foreach (var elB in setB)
                {
                    if (elA.Id == elB.Id) continue;
                    var bbB = elB.get_BoundingBox(null);
                    if (bbB == null) continue;

                    if (BoundingBoxesOverlap(bbA, bbB))
                    {
                        var cx = ((bbA.Min.X + bbA.Max.X) / 2) * 0.3048;
                        var cy = ((bbA.Min.Y + bbA.Max.Y) / 2) * 0.3048;
                        var cz = ((bbA.Min.Z + bbA.Max.Z) / 2) * 0.3048;
                        clashes.Add(new
                        {
                            element_a_id = elA.Id.Value,
                            element_b_id = elB.Id.Value,
                            category_a   = elA.Category?.Name,
                            category_b   = elB.Category?.Name,
                            point        = new { x = cx, y = cy, z = cz }
                        });
                    }
                }
            }

            return Task.FromResult<object>(new { total_clashes = clashes.Count, clashes });
        }

        private static List<Element> CollectByCategories(Document doc, List<string> categories)
        {
            var result = new List<Element>();
            var bicMap = new Dictionary<string, BuiltInCategory>(StringComparer.OrdinalIgnoreCase)
            {
                { "Walls", BuiltInCategory.OST_Walls },
                { "Floors", BuiltInCategory.OST_Floors },
                { "Structural Columns", BuiltInCategory.OST_StructuralColumns },
                { "Ducts", BuiltInCategory.OST_DuctCurves },
                { "Pipes", BuiltInCategory.OST_PipeCurves },
                { "Cable Trays", BuiltInCategory.OST_CableTray },
                { "Conduits", BuiltInCategory.OST_Conduit },
                { "Beams", BuiltInCategory.OST_StructuralFraming },
                { "Mechanical Equipment", BuiltInCategory.OST_MechanicalEquipment },
            };
            foreach (var cat in categories)
            {
                if (bicMap.TryGetValue(cat, out var bic))
                    result.AddRange(new FilteredElementCollector(doc).OfCategory(bic).WhereElementIsNotElementType().ToElements());
            }
            return result;
        }

        private static bool BoundingBoxesOverlap(BoundingBoxXYZ a, BoundingBoxXYZ b)
            => a.Min.X <= b.Max.X && a.Max.X >= b.Min.X
            && a.Min.Y <= b.Max.Y && a.Max.Y >= b.Min.Y
            && a.Min.Z <= b.Max.Z && a.Max.Z >= b.Min.Z;
    }
}
