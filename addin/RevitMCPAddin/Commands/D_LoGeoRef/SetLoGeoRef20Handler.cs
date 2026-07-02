// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.D_LoGeoRef
{
    public class SetLoGeoRef20Handler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            double latitudeDd = parameters["latitude_dd"]?.Value<double>()
                ?? throw new ArgumentException("latitude_dd requis.");
            double longitudeDd = parameters["longitude_dd"]?.Value<double>()
                ?? throw new ArgumentException("longitude_dd requis.");
            double elevationM = parameters["elevation_m"]?.Value<double>() ?? 0.0;

            using var tx = new Transaction(doc, "MCP: SetLoGeoRef20");
            tx.Start();

            var site = doc.SiteLocation;
            site.Latitude = latitudeDd * Math.PI / 180.0;
            site.Longitude = longitudeDd * Math.PI / 180.0;
            // site.Elevation is read-only in Revit 2027 — elevation controlled via ProjectPosition

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                latitude_dd = latitudeDd,
                longitude_dd = longitudeDd,
                elevation_m = elevationM
            });
        }
    }
}
