// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.K_Spaces
{
    public class GetRoomTagsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var viewId = parameters["view_id"]?.Value<long>() ?? throw new ArgumentException("view_id requis.");

            var tags = new FilteredElementCollector(doc, new ElementId(viewId))
                .OfCategory(BuiltInCategory.OST_RoomTags)
                .Cast<RoomTag>()
                .Select(t => new
                {
                    id      = t.Id.Value,
                    room_id = t.Room?.Id.Value,
                    room_name = t.Room?.Name ?? "",
                    position = new { x = t.TagHeadPosition.X * 0.3048, y = t.TagHeadPosition.Y * 0.3048 }
                }).ToList();

            return Task.FromResult<object>(new { count = tags.Count, tags });
        }
    }
}
