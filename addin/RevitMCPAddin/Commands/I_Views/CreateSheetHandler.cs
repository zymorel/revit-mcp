// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.I_Views
{
    public class CreateSheetHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var number    = parameters["number"]?.ToString() ?? throw new ArgumentException("number requis.");
            var name      = parameters["name"]?.ToString() ?? "";
            var tbTypeName = parameters["title_block_type"]?.ToString();

            ElementId tbId = ElementId.InvalidElementId;
            if (!string.IsNullOrEmpty(tbTypeName))
            {
                var tb = new FilteredElementCollector(doc)
                    .OfCategory(BuiltInCategory.OST_TitleBlocks)
                    .WhereElementIsElementType()
                    .Cast<FamilySymbol>()
                    .FirstOrDefault(t => t.Name.Contains(tbTypeName, StringComparison.OrdinalIgnoreCase));
                if (tb != null) tbId = tb.Id;
            }

            using var tx = new Transaction(doc, "MCP: Create Sheet");
            tx.Start();
            var sheet = ViewSheet.Create(doc, tbId);
            sheet.SheetNumber = number;
            sheet.Name = name;
            tx.Commit();

            return Task.FromResult<object>(new { status = "ok", sheet_id = sheet.Id.Value, number, name });
        }
    }
}
