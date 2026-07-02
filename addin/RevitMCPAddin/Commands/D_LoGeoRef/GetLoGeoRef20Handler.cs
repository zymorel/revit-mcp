// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.D_LoGeoRef
{
    public class GetLoGeoRef20Handler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var site = doc.SiteLocation;
            return Task.FromResult<object>(new
            {
                latitude_dd = site.Latitude * 180 / Math.PI,
                longitude_dd = site.Longitude * 180 / Math.PI,
                elevation_m = site.Elevation * 0.3048,
                time_zone = site.TimeZone
            });
        }
    }
}
