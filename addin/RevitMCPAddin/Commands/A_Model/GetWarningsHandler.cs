// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.A_Model
{
    public class GetWarningsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var warnings = doc.GetWarnings();
            var result = warnings.Select(w => new
            {
                description  = w.GetDescriptionText(),
                element_ids  = w.GetFailingElements().Select(id => id.Value).ToList(),
                severity     = w.GetSeverity().ToString()
            }).ToList();

            return Task.FromResult<object>(new { count = result.Count, warnings = result });
        }
    }
}
