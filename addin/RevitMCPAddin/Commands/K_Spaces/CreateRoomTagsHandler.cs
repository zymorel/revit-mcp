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
    public class CreateRoomTagsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var viewId = parameters["view_id"]?.Value<long>() ?? throw new ArgumentException("view_id requis.");
            var view   = doc.GetElement(new ElementId(viewId)) as ViewPlan ?? throw new Exception("Vue FloorPlan introuvable.");

            var rooms = new FilteredElementCollector(doc, view.Id)
                .OfCategory(BuiltInCategory.OST_Rooms)
                .Cast<Room>()
                .Where(r => r.Area > 0)
                .ToList();

            var created = new List<object>();
            using var tx = new Transaction(doc, "MCP: Create Room Tags");
            tx.Start();
            foreach (var room in rooms)
            {
                try
                {
                    var loc = room.Location as LocationPoint;
                    if (loc == null) continue;
                    var uv  = new UV(loc.Point.X, loc.Point.Y);
                    var tag = doc.Create.NewRoomTag(new LinkElementId(room.Id), uv, view.Id);
                    created.Add(new { tag_id = tag.Id.Value, room_id = room.Id.Value });
                }
                catch { }
            }
            tx.Commit();

            return Task.FromResult<object>(new { status = "ok", created_count = created.Count, tags = created });
        }
    }
}
