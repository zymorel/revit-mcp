// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.I_Views
{
    public class HideElementsInViewHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var ids    = parameters["element_ids"]?.ToObject<List<long>>() ?? throw new ArgumentException("element_ids requis.");
            var viewId = parameters["view_id"]?.Value<long>();

            var view = viewId.HasValue
                ? doc.GetElement(new ElementId(viewId.Value)) as View
                : doc.ActiveView;
            if (view == null) throw new Exception("Vue introuvable.");

            var elementIds = ids.Select(id => new ElementId(id)).ToList();
            using var tx = new Transaction(doc, "MCP: Hide Elements");
            tx.Start();
            view.HideElements(elementIds);
            tx.Commit();

            return Task.FromResult<object>(new { status = "ok", hidden_count = elementIds.Count });
        }
    }
}
