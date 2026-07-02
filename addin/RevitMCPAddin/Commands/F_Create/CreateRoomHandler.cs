// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.F_Create
{
    public class CreateRoomHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var pt = parameters["point"] ?? throw new ArgumentException("point requis.");
            string levelName = parameters["level"]?.ToString() ?? throw new ArgumentException("level requis.");
            string roomName = parameters["name"]?.ToString() ?? "Room";
            string roomNumber = parameters["number"]?.ToString() ?? "1";
            string phaseName = parameters["phase"]?.ToString();

            double x = pt["x"]?.Value<double>() ?? 0;
            double y = pt["y"]?.Value<double>() ?? 0;

            var level = new FilteredElementCollector(doc)
                .OfClass(typeof(Level))
                .Cast<Level>()
                .FirstOrDefault(l => l.Name.Equals(levelName, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception($"Level '{levelName}' introuvable.");

            Phase phase = null;
            if (!string.IsNullOrEmpty(phaseName))
            {
                phase = doc.Phases.Cast<Phase>()
                    .FirstOrDefault(p => p.Name.Equals(phaseName, StringComparison.OrdinalIgnoreCase));
            }
            if (phase == null && doc.Phases.Size > 0)
            {
                phase = doc.Phases.Cast<Phase>().Last();
            }

            using var tx = new Transaction(doc, "MCP: CreateRoom");
            tx.Start();

            Room room;
            if (phase != null)
                room = doc.Create.NewRoom(phase);
            else
                room = doc.Create.NewRoom(level, new UV(x, y));

            room.Name = roomName;
            room.Number = roomNumber;

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                room_id = room.Id.Value,
                name = room.Name,
                number = room.Number,
                level = level.Name
            });
        }
    }
}
