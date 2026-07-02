// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.P_DynCode
{
    public class ExecuteDynamoScriptHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            var dynPath = parameters["dyn_path"]?.ToString() ?? throw new ArgumentException("dyn_path requis.");

            if (!System.IO.File.Exists(dynPath))
                throw new Exception($"Script Dynamo introuvable: {dynPath}");

            // L'exécution Dynamo depuis un add-in nécessite DynamoRevit API.
            // Cette implémentation retourne un guide d'utilisation.
            return Task.FromResult<object>(new
            {
                status  = "info",
                dyn_path = dynPath,
                note    = "Pour exécuter Dynamo depuis le MCP, utiliser le Dynamo Player via execute_revit_command " +
                          "avec ID_EXTERNAL_TOOLS_DYNAMO ou intégrer DynamoRevit.dll dans le add-in."
            });
        }
    }
}
