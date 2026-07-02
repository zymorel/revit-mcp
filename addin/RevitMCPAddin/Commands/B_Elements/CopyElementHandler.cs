// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.B_Elements
{
    public class CopyElementHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var idVal = parameters["element_id"]?.Value<long>() ?? throw new ArgumentException("element_id requis.");
            var tp    = parameters["target_point"];
            var dx = tp?["x"]?.Value<double>() ?? 0;
            var dy = tp?["y"]?.Value<double>() ?? 0;
            var dz = tp?["z"]?.Value<double>() ?? 0;

            var el = doc.GetElement(new ElementId(idVal)) ?? throw new Exception($"Élément {idVal} introuvable.");
            var translation = new XYZ(dx / 0.3048, dy / 0.3048, dz / 0.3048);

            using var tx = new Transaction(doc, "MCP: Copy Element");
            tx.Start();
            var newIds = ElementTransformUtils.CopyElement(doc, el.Id, translation);
            tx.Commit();

            return Task.FromResult<object>(new
            {
                status     = "ok",
                source_id  = idVal,
                new_ids    = newIds.Select(id => id.Value).ToList()
            });
        }
    }
}
