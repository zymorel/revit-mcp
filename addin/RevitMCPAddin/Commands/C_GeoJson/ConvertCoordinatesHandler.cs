// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.C_GeoJson
{
    public class ConvertCoordinatesHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var x       = parameters["x"]?.Value<double>() ?? 0;
            var y       = parameters["y"]?.Value<double>() ?? 0;
            var z       = parameters["z"]?.Value<double>() ?? 0;
            var fromCrs = parameters["from_crs"]?.ToString() ?? "internal";

            var site = doc.SiteLocation;
            var pos  = doc.ActiveProjectLocation.GetProjectPosition(XYZ.Zero);

            double lat0 = site.Latitude;
            double lon0 = site.Longitude;
            double angle  = pos.Angle;
            double eastOff  = pos.EastWest  * 0.3048;
            double northOff = pos.NorthSouth * 0.3048;

            double xm = x, ym = y, zm = z;

            if (fromCrs == "internal")
            {
                xm = x * 0.3048;
                ym = y * 0.3048;
                zm = z * 0.3048;
            }

            var rx = xm * Math.Cos(angle) - ym * Math.Sin(angle) + eastOff;
            var ry = xm * Math.Sin(angle) + ym * Math.Cos(angle) + northOff;

            const double R = 6378137.0;
            double lon = lon0 + rx / (R * Math.Cos(lat0));
            double lat = lat0 + ry / R;

            return Task.FromResult<object>(new
            {
                input  = new { x, y, z, from_crs = fromCrs },
                wgs84  = new { latitude = lat * 180 / Math.PI, longitude = lon * 180 / Math.PI, elevation_m = zm },
                project_m = new { x = xm, y = ym, z = zm }
            });
        }
    }
}
