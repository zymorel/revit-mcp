// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.B_Elements
{
    public class MoveElementHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var idVal = parameters["element_id"]?.Value<long>() ?? throw new ArgumentException("element_id requis.");
            var dx = parameters["dx"]?.Value<double>() ?? 0;
            var dy = parameters["dy"]?.Value<double>() ?? 0;
            var dz = parameters["dz"]?.Value<double>() ?? 0;

            var el = doc.GetElement(new ElementId(idVal)) ?? throw new Exception($"Élément {idVal} introuvable.");

            // Convertir mètres → pieds internes Revit
            var translation = new XYZ(dx / 0.3048, dy / 0.3048, dz / 0.3048);

            using var tx = new Transaction(doc, "MCP: Move Element");
            tx.Start();
            ElementTransformUtils.MoveElement(doc, el.Id, translation);
            tx.Commit();

            return Task.FromResult<object>(new { status = "ok", element_id = idVal, dx, dy, dz });
        }
    }
}
