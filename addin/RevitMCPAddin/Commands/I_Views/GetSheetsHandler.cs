// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.I_Views
{
    public class GetSheetsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var sheets = new FilteredElementCollector(doc)
                .OfClass(typeof(ViewSheet))
                .Cast<ViewSheet>()
                .Select(s => new
                {
                    id = s.Id.Value,
                    number = s.SheetNumber,
                    name = s.Name,
                    sheet_number = s.SheetNumber
                })
                .ToList<object>();

            return Task.FromResult<object>(new
            {
                count = sheets.Count,
                sheets
            });
        }
    }
}
