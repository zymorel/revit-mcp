// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.K_Spaces
{
    public class GetAreasHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var areas = new FilteredElementCollector(doc)
                .OfCategory(BuiltInCategory.OST_Areas)
                .WhereElementIsNotElementType()
                .ToElements()
                .Select(el => new
                {
                    id          = el.Id.Value,
                    name        = el.Name,
                    area_m2     = Math.Round((el.LookupParameter("Area")?.AsDouble() ?? 0) * 0.3048 * 0.3048, 3),
                    area_scheme = el.LookupParameter("Area Scheme")?.AsString() ?? "",
                    level       = doc.GetElement(el.LevelId)?.Name ?? ""
                }).ToList();

            return Task.FromResult<object>(new { count = areas.Count, areas });
        }
    }
}
