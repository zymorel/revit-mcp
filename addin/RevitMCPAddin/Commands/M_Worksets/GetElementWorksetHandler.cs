// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.M_Worksets
{
    public class GetElementWorksetHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var idVal = parameters["element_id"]?.Value<long>() ?? throw new ArgumentException("element_id requis.");
            if (!doc.IsWorkshared) return Task.FromResult<object>(new { is_workshared = false });

            var info = WorksharingUtils.GetWorksharingTooltipInfo(doc, new ElementId(idVal));
            return Task.FromResult<object>(new
            {
                element_id = idVal,
                owner      = info.Owner,
                last_changed_by = info.LastChangedBy
            });
        }
    }
}
