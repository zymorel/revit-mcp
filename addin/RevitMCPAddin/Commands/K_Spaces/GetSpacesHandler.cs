// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Mechanical;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.K_Spaces
{
    public class GetSpacesHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var spaces = new FilteredElementCollector(doc)
                .OfCategory(BuiltInCategory.OST_MEPSpaces)
                .Cast<Space>()
                .Where(s => s.Area > 0)
                .Select(s => new
                {
                    id        = s.Id.Value,
                    name      = s.Name,
                    number    = s.Number,
                    level     = s.Level?.Name ?? "",
                    area_m2   = Math.Round(s.Area * 0.3048 * 0.3048, 3),
                    volume_m3 = Math.Round(s.Volume * Math.Pow(0.3048, 3), 3),
                }).ToList();

            return Task.FromResult<object>(new { count = spaces.Count, spaces });
        }
    }
}
