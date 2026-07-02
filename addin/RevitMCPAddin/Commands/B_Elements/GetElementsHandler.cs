// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.B_Elements
{
    public class GetElementsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var categoryName = parameters["category"]?.ToString();
            var levelName    = parameters["level"]?.ToString();
            var familyName   = parameters["family"]?.ToString();
            var typeName     = parameters["type_name"]?.ToString();

            var collector = new FilteredElementCollector(doc).WhereElementIsNotElementType();

            if (!string.IsNullOrEmpty(categoryName))
            {
                var bic = GetBuiltInCategory(categoryName);
                if (bic != BuiltInCategory.INVALID)
                    collector = collector.OfCategory(bic);
            }

            var elements = collector.ToElements();

            // Filtre niveau
            Level targetLevel = null;
            if (!string.IsNullOrEmpty(levelName))
            {
                targetLevel = new FilteredElementCollector(doc)
                    .OfClass(typeof(Level))
                    .Cast<Level>()
                    .FirstOrDefault(l => l.Name.Equals(levelName, StringComparison.OrdinalIgnoreCase));
            }

            var result = new List<object>();
            foreach (var el in elements)
            {
                // Filtre famille/type
                if (!string.IsNullOrEmpty(familyName) || !string.IsNullOrEmpty(typeName))
                {
                    if (el is FamilyInstance fi)
                    {
                        if (!string.IsNullOrEmpty(familyName) &&
                            !fi.Symbol.Family.Name.Contains(familyName, StringComparison.OrdinalIgnoreCase))
                            continue;
                        if (!string.IsNullOrEmpty(typeName) &&
                            !fi.Symbol.Name.Contains(typeName, StringComparison.OrdinalIgnoreCase))
                            continue;
                    }
                }

                var levelId = el.LevelId;
                if (targetLevel != null && levelId != targetLevel.Id) continue;

                var bbox = el.get_BoundingBox(null);
                result.Add(new
                {
                    id       = el.Id.Value,
                    name     = el.Name,
                    category = el.Category?.Name ?? "",
                    family   = (el as FamilyInstance)?.Symbol?.Family?.Name ?? "",
                    type     = (el as FamilyInstance)?.Symbol?.Name ?? "",
                    level    = levelId.Value != -1 ? doc.GetElement(levelId)?.Name ?? "" : "",
                    bounding_box = bbox != null ? new
                    {
                        min = new { x = bbox.Min.X * 0.3048, y = bbox.Min.Y * 0.3048, z = bbox.Min.Z * 0.3048 },
                        max = new { x = bbox.Max.X * 0.3048, y = bbox.Max.Y * 0.3048, z = bbox.Max.Z * 0.3048 },
                    } : null
                });
            }

            return Task.FromResult<object>(new { count = result.Count, elements = result });
        }

        private static BuiltInCategory GetBuiltInCategory(string name)
        {
            var map = new Dictionary<string, BuiltInCategory>(StringComparer.OrdinalIgnoreCase)
            {
                { "Walls",             BuiltInCategory.OST_Walls },
                { "Floors",            BuiltInCategory.OST_Floors },
                { "Roofs",             BuiltInCategory.OST_Roofs },
                { "Doors",             BuiltInCategory.OST_Doors },
                { "Windows",           BuiltInCategory.OST_Windows },
                { "Columns",           BuiltInCategory.OST_Columns },
                { "Structural Columns",BuiltInCategory.OST_StructuralColumns },
                { "Beams",             BuiltInCategory.OST_StructuralFraming },
                { "Rooms",             BuiltInCategory.OST_Rooms },
                { "Levels",            BuiltInCategory.OST_Levels },
                { "Grids",             BuiltInCategory.OST_Grids },
                { "Furniture",         BuiltInCategory.OST_Furniture },
                { "Ducts",             BuiltInCategory.OST_DuctCurves },
                { "Pipes",             BuiltInCategory.OST_PipeCurves },
                { "Cable Trays",       BuiltInCategory.OST_CableTray },
                { "Conduits",          BuiltInCategory.OST_Conduit },
                { "Topography",        BuiltInCategory.OST_Topography },
                { "Curtain Panels",    BuiltInCategory.OST_CurtainWallPanels },
                { "Mechanical Equipment", BuiltInCategory.OST_MechanicalEquipment },
                { "Electrical Equipment", BuiltInCategory.OST_ElectricalEquipment },
                { "Plumbing Fixtures", BuiltInCategory.OST_PlumbingFixtures },
            };
            return map.TryGetValue(name, out var bic) ? bic : BuiltInCategory.INVALID;
        }
    }
}
