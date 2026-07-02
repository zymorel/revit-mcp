// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.C_GeoJson
{
    public class GetBoundingBoxesHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var catName = parameters["category"]?.ToString() ?? "Walls";
            var bic = BuiltInCategory.OST_Walls;
            Enum.TryParse(catName, out bic);

            var elements = new FilteredElementCollector(doc)
                .WhereElementIsNotElementType()
                .OfCategory(bic)
                .ToElements();

            var result = elements
                .Select(el =>
                {
                    var bb = el.get_BoundingBox(null);
                    if (bb == null) return null;
                    return new
                    {
                        id = el.Id.Value,
                        name = el.Name,
                        min = new { x = bb.Min.X * 0.3048, y = bb.Min.Y * 0.3048, z = bb.Min.Z * 0.3048 },
                        max = new { x = bb.Max.X * 0.3048, y = bb.Max.Y * 0.3048, z = bb.Max.Z * 0.3048 }
                    };
                })
                .Where(r => r != null)
                .ToList();

            return Task.FromResult<object>(new { count = result.Count, bounding_boxes = result });
        }
    }
}
