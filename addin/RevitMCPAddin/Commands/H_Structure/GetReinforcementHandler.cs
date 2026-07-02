// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.H_Structure
{
    public class GetReinforcementHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var rebars = new FilteredElementCollector(doc)
                .OfClass(typeof(Rebar))
                .Cast<Rebar>()
                .ToList();

            var result = rebars.Select(r =>
            {
                var barType = r.GetTypeId() != ElementId.InvalidElementId
                    ? doc.GetElement(r.GetTypeId())?.Name ?? string.Empty
                    : string.Empty;

                double diameterM = 0;
                var diamParam = r.get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
                if (diamParam != null) diameterM = diamParam.AsDouble() * 0.3048;

                return new
                {
                    id = r.Id.Value,
                    bar_type = barType,
                    diameter_m = diameterM,
                    host_id = r.GetHostId()?.Value ?? -1
                };
            }).ToList<object>();

            return Task.FromResult<object>(new
            {
                count = result.Count,
                rebars = result
            });
        }
    }
}
