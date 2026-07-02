// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.C_GeoJson
{
    public class GetFloorPlanGeometryHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var levelName = parameters["level"]?.ToString();
            var polygons  = new List<object>();

            var walls = new FilteredElementCollector(doc)
                .OfCategory(BuiltInCategory.OST_Walls)
                .WhereElementIsNotElementType()
                .Cast<Wall>()
                .ToList();

            foreach (var wall in walls)
            {
                if (!string.IsNullOrEmpty(levelName))
                {
                    var lvl = doc.GetElement(wall.LevelId) as Level;
                    if (lvl == null || !lvl.Name.Equals(levelName, StringComparison.OrdinalIgnoreCase)) continue;
                }

                var curve = (wall.Location as LocationCurve)?.Curve;
                if (curve == null) continue;

                var pts = curve.Tessellate().Select(pt => new
                {
                    x = pt.X * 0.3048,
                    y = pt.Y * 0.3048
                }).ToList();

                polygons.Add(new { id = wall.Id.Value, type = "Wall", points = pts });
            }

            return Task.FromResult<object>(new { count = polygons.Count, polygons });
        }
    }
}
