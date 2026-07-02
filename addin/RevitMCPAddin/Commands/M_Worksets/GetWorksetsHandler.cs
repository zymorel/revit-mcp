// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.M_Worksets
{
    public class GetWorksetsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");
            if (!doc.IsWorkshared) return Task.FromResult<object>(new { is_workshared = false });

            var worksets = new FilteredWorksetCollector(doc)
                .OfKind(WorksetKind.UserWorkset)
                .ToList()
                .Select(w => new
                {
                    id            = w.Id.IntegerValue,
                    name          = w.Name,
                    owner         = w.Owner,
                    is_open       = w.IsOpen,
                    is_editable   = w.IsEditable,
                }).ToList();

            return Task.FromResult<object>(new { is_workshared = true, count = worksets.Count, worksets });
        }
    }
}
