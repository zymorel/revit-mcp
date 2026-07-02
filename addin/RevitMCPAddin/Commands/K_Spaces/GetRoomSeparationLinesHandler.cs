// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.K_Spaces
{
    public class GetRoomSeparationLinesHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var lines = new FilteredElementCollector(doc)
                .OfCategory(BuiltInCategory.OST_RoomSeparationLines)
                .WhereElementIsNotElementType()
                .ToElements()
                .Select(el =>
                {
                    var curve = (el.Location as LocationCurve)?.Curve;
                    return new
                    {
                        id    = el.Id.Value,
                        level = doc.GetElement(el.LevelId)?.Name ?? "",
                        start = curve != null ? new { x = curve.GetEndPoint(0).X * 0.3048, y = curve.GetEndPoint(0).Y * 0.3048 } : null,
                        end   = curve != null ? new { x = curve.GetEndPoint(1).X * 0.3048, y = curve.GetEndPoint(1).Y * 0.3048 } : null,
                    };
                }).ToList();

            return Task.FromResult<object>(new { count = lines.Count, lines });
        }
    }
}
