// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.N_Phases
{
    public class CreatePhaseHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            // L'API Revit ne permet pas d'ajouter des phases via l'API publique directement.
            // Il faut passer par PhaseArray et l'API interne ou le journal Revit.
            return Task.FromResult<object>(new
            {
                status = "not_supported",
                note   = "La création de phase via l'API publique Revit nécessite un accès journal ou Dynamo. Utiliser execute_csharp_snippet ou execute_dynamo_script."
            });
        }
    }
}
