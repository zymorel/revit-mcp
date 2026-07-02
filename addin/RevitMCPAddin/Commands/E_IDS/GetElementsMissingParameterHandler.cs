// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.E_IDS
{
    public class GetElementsMissingParameterHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var categoryName = parameters["category"]?.ToString()
                ?? throw new ArgumentException("category requis.");
            var paramName = parameters["parameter_name"]?.ToString()
                ?? throw new ArgumentException("parameter_name requis.");

            var collector = new FilteredElementCollector(doc)
                .WhereElementIsNotElementType()
                .ToElements();

            var missing = new List<object>();
            foreach (var el in collector)
            {
                if (el.Category == null) continue;
                if (!el.Category.Name.Equals(categoryName, StringComparison.OrdinalIgnoreCase)) continue;
                if (el.LookupParameter(paramName) == null)
                {
                    missing.Add(new { id = el.Id.Value, name = el.Name });
                }
            }

            return Task.FromResult<object>(new
            {
                category = categoryName,
                parameter_name = paramName,
                count = missing.Count,
                elements = missing
            });
        }
    }
}
