// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.K_Spaces
{
    public class CheckRoomComplianceHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var requiredParams = parameters["required_params"]?.ToObject<List<string>>() ?? new List<string>();

            var rooms = new FilteredElementCollector(doc)
                .OfCategory(BuiltInCategory.OST_Rooms)
                .Cast<Room>().Where(r => r.Area > 0).ToList();

            var compliant     = new List<object>();
            var non_compliant = new List<object>();

            foreach (var room in rooms)
            {
                var missing = requiredParams
                    .Where(p => string.IsNullOrEmpty(room.LookupParameter(p)?.AsString()))
                    .ToList();

                if (missing.Count == 0)
                    compliant.Add(new { id = room.Id.Value, name = room.Name, number = room.Number });
                else
                    non_compliant.Add(new { id = room.Id.Value, name = room.Name, number = room.Number, missing_params = missing });
            }

            return Task.FromResult<object>(new
            {
                total        = rooms.Count,
                compliant_count    = compliant.Count,
                non_compliant_count = non_compliant.Count,
                compliant,
                non_compliant
            });
        }
    }
}
