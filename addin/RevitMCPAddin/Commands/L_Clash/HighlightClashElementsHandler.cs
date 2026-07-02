// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.L_Clash
{
    public class HighlightClashElementsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var clashIds = parameters["clash_ids"] as JArray ?? new JArray();
            var allIds   = new List<ElementId>();

            foreach (var clash in clashIds)
            {
                var idA = clash["element_a_id"]?.Value<long>();
                var idB = clash["element_b_id"]?.Value<long>();
                if (idA.HasValue) allIds.Add(new ElementId(idA.Value));
                if (idB.HasValue) allIds.Add(new ElementId(idB.Value));
            }

            var view = doc.ActiveView;
            using var tx = new Transaction(doc, "MCP: Highlight Clashes");
            tx.Start();
            // Isoler les éléments en clash dans la vue active
            if (allIds.Count > 0)
                view.IsolateElementsTemporary(allIds.Distinct().ToList());
            tx.Commit();

            return Task.FromResult<object>(new { status = "ok", highlighted_count = allIds.Distinct().Count() });
        }
    }
}
