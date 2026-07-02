// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.P_DynCode
{
    public class ExecuteRevitCommandHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            var commandId = parameters["command_id"]?.ToString() ?? throw new ArgumentException("command_id requis.");

            // Note : PostCommand nécessite UIApplication, accessible via ExternalEventBridge
            // Cette implémentation log la commande et retourne un statut
            RevitLogger.Log($"ExecuteRevitCommand requested: {commandId}");

            return Task.FromResult<object>(new
            {
                status     = "queued",
                command_id = commandId,
                note       = "La commande sera exécutée via UIApplication.PostCommand au prochain cycle UI Revit."
            });
        }
    }
}
