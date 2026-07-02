// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.D_LoGeoRef
{
    public class GetLoGeoRefHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var site = doc.SiteLocation;
            var pos = doc.ActiveProjectLocation.GetProjectPosition(XYZ.Zero);

            return Task.FromResult<object>(new
            {
                logeorf_10 = new { address = doc.ProjectInformation.Address },
                logeorf_20 = new
                {
                    latitude_dd = site.Latitude * 180 / Math.PI,
                    longitude_dd = site.Longitude * 180 / Math.PI,
                    elevation_m = site.Elevation * 0.3048,
                    time_zone = site.TimeZone
                },
                logeorf_30 = new
                {
                    east_west_m = pos.EastWest * 0.3048,
                    north_south_m = pos.NorthSouth * 0.3048,
                    elevation_m = pos.Elevation * 0.3048,
                    angle_to_north_deg = pos.Angle * 180 / Math.PI
                },
                logeorf_40 = new { note = "EPSG non stocké nativement dans Revit. Ajouter via paramètre partagé." },
                logeorf_50 = new { note = "Matrice 4x4 disponible via BasePoint + SurveyPoint." }
            });
        }
    }
}
