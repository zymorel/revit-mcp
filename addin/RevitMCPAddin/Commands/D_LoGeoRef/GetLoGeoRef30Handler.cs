// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.D_LoGeoRef
{
    public class GetLoGeoRef30Handler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var pos = doc.ActiveProjectLocation.GetProjectPosition(XYZ.Zero);
            return Task.FromResult<object>(new
            {
                east_west_m = pos.EastWest * 0.3048,
                north_south_m = pos.NorthSouth * 0.3048,
                elevation_m = pos.Elevation * 0.3048,
                angle_to_north_deg = pos.Angle * 180 / Math.PI
            });
        }
    }
}
