// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.M_Worksets
{
    public class GetWorksharingStatusHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            return Task.FromResult<object>(new
            {
                is_workshared   = doc.IsWorkshared,
                is_detached     = doc.IsDetached,
                path            = doc.PathName,
                title           = doc.Title
            });
        }
    }
}
