// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.C_GeoJson
{
    public class ExportGeoJsonHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var categoryName = parameters["category"]?.ToString() ?? "Walls";
            var levelName    = parameters["level"]?.ToString();

            // Lire le géoréférencement
            var site = doc.SiteLocation;
            var pos  = doc.ActiveProjectLocation.GetProjectPosition(XYZ.Zero);

            double lat0   = site.Latitude;   // radians
            double lon0   = site.Longitude;  // radians
            double angle  = pos.Angle;       // rotation projet (radians)
            double eastOff  = pos.EastWest  * 0.3048;  // mètres
            double northOff = pos.NorthSouth * 0.3048; // mètres

            // Collecter les éléments
            var bic = GetBuiltInCategory(categoryName);
            var collector = new FilteredElementCollector(doc).WhereElementIsNotElementType();
            if (bic != BuiltInCategory.INVALID)
                collector = collector.OfCategory(bic);

            var features = new List<object>();

            foreach (var el in collector.ToElements())
            {
                if (!string.IsNullOrEmpty(levelName))
                {
                    var lvl = doc.GetElement(el.LevelId) as Level;
                    if (lvl == null || !lvl.Name.Equals(levelName, StringComparison.OrdinalIgnoreCase))
                        continue;
                }

                var bbox = el.get_BoundingBox(null);
                if (bbox == null) continue;

                // Centre BBox en pieds → mètres
                var cx = ((bbox.Min.X + bbox.Max.X) / 2) * 0.3048;
                var cy = ((bbox.Min.Y + bbox.Max.Y) / 2) * 0.3048;

                // Rotation projet
                var rx = cx * Math.Cos(angle) - cy * Math.Sin(angle) + eastOff;
                var ry = cx * Math.Sin(angle) + cy * Math.Cos(angle) + northOff;

                // Conversion WGS84 (approximation locale)
                const double R = 6378137.0;
                double lon = lon0 + (rx / (R * Math.Cos(lat0)));
                double lat = lat0 + (ry / R);

                double lonDeg = lon * 180.0 / Math.PI;
                double latDeg = lat * 180.0 / Math.PI;

                features.Add(new
                {
                    type = "Feature",
                    properties = new
                    {
                        id       = el.Id.Value,
                        name     = el.Name,
                        category = el.Category?.Name,
                        level    = doc.GetElement(el.LevelId)?.Name
                    },
                    geometry = new
                    {
                        type        = "Point",
                        coordinates = new[] { lonDeg, latDeg }
                    }
                });
            }

            var geojson = new
            {
                type     = "FeatureCollection",
                features,
                crs      = new { type = "name", properties = new { name = "EPSG:4326" } }
            };

            return Task.FromResult<object>(new
            {
                geojson    = Newtonsoft.Json.JsonConvert.SerializeObject(geojson, Newtonsoft.Json.Formatting.Indented),
                feature_count = features.Count
            });
        }

        private static BuiltInCategory GetBuiltInCategory(string name)
        {
            var map = new Dictionary<string, BuiltInCategory>(StringComparer.OrdinalIgnoreCase)
            {
                { "Walls",   BuiltInCategory.OST_Walls },
                { "Floors",  BuiltInCategory.OST_Floors },
                { "Roofs",   BuiltInCategory.OST_Roofs },
                { "Columns", BuiltInCategory.OST_StructuralColumns },
                { "Rooms",   BuiltInCategory.OST_Rooms },
            };
            return map.TryGetValue(name, out var bic) ? bic : BuiltInCategory.INVALID;
        }
    }
}
