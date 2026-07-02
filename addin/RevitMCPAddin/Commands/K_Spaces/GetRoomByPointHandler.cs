// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.K_Spaces
{
    public class GetRoomByPointHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var x = (parameters["x"]?.Value<double>() ?? 0) / 0.3048;
            var y = (parameters["y"]?.Value<double>() ?? 0) / 0.3048;
            var z = (parameters["z"]?.Value<double>() ?? 0) / 0.3048;

            var point = new XYZ(x, y, z);
            var room  = doc.GetRoomAtPoint(point);

            if (room == null) return Task.FromResult<object>(new { found = false, point = new { x, y, z } });

            return Task.FromResult<object>(new
            {
                found   = true,
                id      = room.Id.Value,
                name    = room.Name,
                number  = room.Number,
                level   = room.Level?.Name,
                area_m2 = Math.Round(room.Area * 0.3048 * 0.3048, 3)
            });
        }
    }
}
