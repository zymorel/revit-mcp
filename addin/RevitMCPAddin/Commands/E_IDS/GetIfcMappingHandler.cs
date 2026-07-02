// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.E_IDS
{
    public class GetIfcMappingHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var elements = new FilteredElementCollector(doc)
                .WhereElementIsNotElementType()
                .ToElements();

            var mappings = new List<object>();
            foreach (var el in elements)
            {
                if (el.Category == null) continue;
                var param = el.LookupParameter("IfcExportAs");
                var ifcType = param?.AsString() ?? string.Empty;
                mappings.Add(new
                {
                    id = el.Id.Value,
                    name = el.Name,
                    category = el.Category.Name,
                    ifc_type = ifcType
                });
            }

            return Task.FromResult<object>(new
            {
                count = mappings.Count,
                mappings
            });
        }
    }
}
