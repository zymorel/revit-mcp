// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.O_Export
{
    public class ExportCobieHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            return Task.FromResult<object>(new
            {
                status = "info",
                note   = "L'export COBie nécessite le plugin Autodesk COBie Extension ou l'API IFC4 COBie. " +
                         "Installer 'COBie Extension for Revit' depuis Autodesk App Store, puis utiliser execute_revit_command."
            });
        }
    }
}
