// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.B_Elements
{
    public class DeleteElementsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var ids = parameters["element_ids"]?.ToObject<List<long>>()
                ?? throw new ArgumentException("element_ids requis.");

            var elementIds = ids.Select(id => new ElementId(id)).ToList();

            using var tx = new Transaction(doc, "MCP: Delete Elements");
            tx.Start();
            var deleted = doc.Delete(elementIds);
            tx.Commit();

            return Task.FromResult<object>(new
            {
                status        = "ok",
                deleted_count = deleted.Count,
                deleted_ids   = deleted.Select(id => id.Value).ToList()
            });
        }
    }
}
