// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.K_Spaces
{
    public class GetRoomsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var rooms = new FilteredElementCollector(doc)
                .OfCategory(BuiltInCategory.OST_Rooms)
                .Cast<Room>()
                .Where(r => r.Area > 0)
                .Select(r => new
                {
                    id          = r.Id.Value,
                    name        = r.Name,
                    number      = r.Number,
                    level       = r.Level?.Name ?? "",
                    area_m2     = Math.Round(r.Area * 0.3048 * 0.3048, 3),
                    perimeter_m = Math.Round(r.Perimeter * 0.3048, 3),
                    volume_m3   = Math.Round(r.Volume * Math.Pow(0.3048, 3), 3),
                    department  = r.LookupParameter("Department")?.AsString() ?? "",
                    occupancy   = r.LookupParameter("Occupancy")?.AsString() ?? ""
                }).ToList();

            return Task.FromResult<object>(new { count = rooms.Count, rooms });
        }
    }
}
