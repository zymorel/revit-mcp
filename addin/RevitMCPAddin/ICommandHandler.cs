// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin
{
    public interface ICommandHandler
    {
        Task<object> ExecuteAsync(JObject parameters, Document doc);
    }
}
