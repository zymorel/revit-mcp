// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.P_DynCode
{
    public class GetAvailableCommandsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            var commands = new[]
            {
                new { id = "ID_SAVE_FILE",                  description = "Sauvegarder le fichier" },
                new { id = "ID_FILE_SAVE_AS",               description = "Enregistrer sous" },
                new { id = "ID_SYNC_WITH_CENTRAL",          description = "Synchroniser avec le fichier central" },
                new { id = "ID_RELOAD_LATEST",              description = "Recharger la dernière version" },
                new { id = "ID_PURGE_UNUSED",               description = "Purger les éléments inutilisés" },
                new { id = "ID_AUDIT",                      description = "Auditer le fichier" },
                new { id = "ID_EXTERNAL_TOOLS_DYNAMO",      description = "Lancer Dynamo" },
                new { id = "ID_EXTERNAL_TOOLS_DYNAMO_PLAYER", description = "Lancer Dynamo Player" },
                new { id = "ID_CLOSE_WORKSETS",             description = "Fermer les worksets" },
                new { id = "ID_VIEW_APPLY_TEMPLATE",        description = "Appliquer un gabarit de vue" },
            };

            return Task.FromResult<object>(new { count = commands.Length, commands });
        }
    }
}
