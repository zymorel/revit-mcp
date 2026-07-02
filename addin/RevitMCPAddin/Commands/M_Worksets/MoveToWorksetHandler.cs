// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.M_Worksets
{
    public class MoveToWorksetHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var ids       = parameters["element_ids"]?.ToObject<List<long>>() ?? throw new ArgumentException("element_ids requis.");
            var worksetId = parameters["workset_id"]?.Value<int>() ?? throw new ArgumentException("workset_id requis.");

            using var tx = new Transaction(doc, "MCP: Move to Workset");
            tx.Start();
            foreach (var id in ids)
            {
                var el = doc.GetElement(new ElementId(id));
                if (el == null) continue;
                var p = el.get_Parameter(BuiltInParameter.ELEM_PARTITION_PARAM);
                if (p != null && !p.IsReadOnly)
                    p.Set(worksetId);
            }
            tx.Commit();

            return Task.FromResult<object>(new { status = "ok", moved_count = ids.Count, workset_id = worksetId });
        }
    }
}
