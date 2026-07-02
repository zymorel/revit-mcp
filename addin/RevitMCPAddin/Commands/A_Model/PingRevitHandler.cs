// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.A_Model
{
    public class PingRevitHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            var app = doc?.Application;
            return Task.FromResult<object>(new
            {
                status = "ok",
                version = app != null ? $"Revit {app.VersionNumber}" : "Revit (no doc)",
                addin = "v1.0",
                document_open = doc != null
            });
        }
    }
}
