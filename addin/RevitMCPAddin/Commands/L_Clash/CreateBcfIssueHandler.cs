// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.L_Clash
{
    public class CreateBcfIssueHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            var title      = parameters["title"]?.ToString() ?? "Issue sans titre";
            var desc       = parameters["description"]?.ToString() ?? "";
            var elementIds = parameters["element_ids"]?.ToObject<List<long>>() ?? new List<long>();
            var priority   = parameters["priority"]?.ToString() ?? "Normal";

            var issue = new
            {
                id          = Guid.NewGuid().ToString(),
                title,
                description = desc,
                priority,
                status      = "Open",
                created     = DateTime.UtcNow.ToString("o"),
                element_ids = elementIds,
                note        = "Issue créée en mémoire. Exporter en BCF avec un outil dédié (IfcOpenShell, xBIM)."
            };

            return Task.FromResult<object>(issue);
        }
    }
}
