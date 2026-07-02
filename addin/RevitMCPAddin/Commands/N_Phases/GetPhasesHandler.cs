// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.N_Phases
{
    public class GetPhasesHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var phases = doc.Phases.Cast<Phase>()
                .Select((p, i) => new { id = p.Id.Value, name = p.Name, sequence_number = i + 1 })
                .ToList();

            return Task.FromResult<object>(new { count = phases.Count, phases });
        }
    }
}
