// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.M_Worksets
{
    public class GetBorrowedElementsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");
            if (!doc.IsWorkshared) return Task.FromResult<object>(new { is_workshared = false, borrowed = new List<object>() });

            var borrowed = new List<object>();
            var elements = new FilteredElementCollector(doc).WhereElementIsNotElementType().ToElements();

            foreach (var el in elements)
            {
                var status = WorksharingUtils.GetCheckoutStatus(doc, el.Id);
                if (status == CheckoutStatus.OwnedByOtherUser)
                {
                    var info = WorksharingUtils.GetWorksharingTooltipInfo(doc, el.Id);
                    borrowed.Add(new { id = el.Id.Value, name = el.Name, owner = info.Owner });
                }
            }

            return Task.FromResult<object>(new { count = borrowed.Count, borrowed });
        }
    }
}
