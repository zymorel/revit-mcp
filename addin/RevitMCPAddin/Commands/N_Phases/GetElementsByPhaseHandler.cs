// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.N_Phases
{
    public class GetElementsByPhaseHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var phaseName = parameters["phase_name"]?.ToString() ?? throw new ArgumentException("phase_name requis.");
            var filter    = parameters["filter"]?.ToString() ?? "New";

            var phase = doc.Phases.Cast<Phase>()
                .FirstOrDefault(p => p.Name.Equals(phaseName, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception($"Phase '{phaseName}' introuvable.");

            var param = filter == "Demolished"
                ? BuiltInParameter.PHASE_DEMOLISHED
                : BuiltInParameter.PHASE_CREATED;

            var elements = new FilteredElementCollector(doc)
                .WhereElementIsNotElementType()
                .ToElements()
                .Where(el =>
                {
                    var p = el.get_Parameter(param);
                    return p != null && p.AsElementId() == phase.Id;
                })
                .Select(el => new { id = el.Id.Value, name = el.Name, category = el.Category?.Name })
                .ToList();

            return Task.FromResult<object>(new { phase = phaseName, filter, count = elements.Count, elements });
        }
    }
}
