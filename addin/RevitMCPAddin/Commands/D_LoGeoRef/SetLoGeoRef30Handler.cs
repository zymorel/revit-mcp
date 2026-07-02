// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.D_LoGeoRef
{
    public class SetLoGeoRef30Handler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            double eastWestM = parameters["east_west_m"]?.Value<double>()
                ?? throw new ArgumentException("east_west_m requis.");
            double northSouthM = parameters["north_south_m"]?.Value<double>()
                ?? throw new ArgumentException("north_south_m requis.");
            double elevationM = parameters["elevation_m"]?.Value<double>() ?? 0.0;
            double angleDeg = parameters["angle_deg"]?.Value<double>() ?? 0.0;

            using var tx = new Transaction(doc, "MCP: SetLoGeoRef30");
            tx.Start();

            var newPos = new ProjectPosition(
                eastWestM / 0.3048,
                northSouthM / 0.3048,
                elevationM / 0.3048,
                angleDeg * Math.PI / 180.0
            );
            doc.ActiveProjectLocation.SetProjectPosition(XYZ.Zero, newPos);

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                east_west_m = eastWestM,
                north_south_m = northSouthM,
                elevation_m = elevationM,
                angle_deg = angleDeg
            });
        }
    }
}
