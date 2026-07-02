// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.E_IDS
{
    public class CheckNamingConventionsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var categoryName = parameters["category"]?.ToString()
                ?? throw new ArgumentException("category requis.");
            var pattern = parameters["pattern"]?.ToString()
                ?? throw new ArgumentException("pattern requis.");

            var collector = new FilteredElementCollector(doc)
                .WhereElementIsNotElementType()
                .ToElements();

            var conformes = new List<object>();
            var nonConformes = new List<object>();

            foreach (var el in collector)
            {
                if (el.Category == null) continue;
                if (!el.Category.Name.Equals(categoryName, StringComparison.OrdinalIgnoreCase)) continue;

                var item = new { id = el.Id.Value, name = el.Name };
                if (Regex.IsMatch(el.Name, pattern))
                    conformes.Add(item);
                else
                    nonConformes.Add(item);
            }

            return Task.FromResult<object>(new
            {
                category = categoryName,
                pattern,
                conformes_count = conformes.Count,
                non_conformes_count = nonConformes.Count,
                conformes,
                non_conformes = nonConformes
            });
        }
    }
}
