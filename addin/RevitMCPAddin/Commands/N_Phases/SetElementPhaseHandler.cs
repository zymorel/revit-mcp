// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.N_Phases
{
    public class SetElementPhaseHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var idVal         = parameters["element_id"]?.Value<long>() ?? throw new ArgumentException("element_id requis.");
            var phaseCreated  = parameters["phase_created"]?.ToString();
            var phaseDemolish = parameters["phase_demolished"]?.ToString();

            var el = doc.GetElement(new ElementId(idVal)) ?? throw new Exception($"Élément {idVal} introuvable.");

            using var tx = new Transaction(doc, "MCP: Set Element Phase");
            tx.Start();

            if (!string.IsNullOrEmpty(phaseCreated))
            {
                var phase = doc.Phases.Cast<Phase>()
                    .FirstOrDefault(p => p.Name.Equals(phaseCreated, StringComparison.OrdinalIgnoreCase));
                if (phase != null)
                    el.get_Parameter(BuiltInParameter.PHASE_CREATED)?.Set(phase.Id);
            }

            if (!string.IsNullOrEmpty(phaseDemolish))
            {
                var phase = doc.Phases.Cast<Phase>()
                    .FirstOrDefault(p => p.Name.Equals(phaseDemolish, StringComparison.OrdinalIgnoreCase));
                if (phase != null)
                    el.get_Parameter(BuiltInParameter.PHASE_DEMOLISHED)?.Set(phase.Id);
            }

            tx.Commit();
            return Task.FromResult<object>(new { status = "ok", element_id = idVal });
        }
    }
}
