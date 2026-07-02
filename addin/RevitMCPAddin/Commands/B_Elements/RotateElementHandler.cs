// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.B_Elements
{
    public class RotateElementHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var idVal   = parameters["element_id"]?.Value<long>() ?? throw new ArgumentException("element_id requis.");
            var degrees = parameters["angle_degrees"]?.Value<double>() ?? throw new ArgumentException("angle_degrees requis.");
            var ap      = parameters["axis_point"];
            var px = ap?["x"]?.Value<double>() ?? 0;
            var py = ap?["y"]?.Value<double>() ?? 0;

            var el = doc.GetElement(new ElementId(idVal)) ?? throw new Exception($"Élément {idVal} introuvable.");
            var origin = new XYZ(px / 0.3048, py / 0.3048, 0);
            var axis   = Line.CreateUnbound(origin, XYZ.BasisZ);
            var radians = degrees * Math.PI / 180.0;

            using var tx = new Transaction(doc, "MCP: Rotate Element");
            tx.Start();
            ElementTransformUtils.RotateElement(doc, el.Id, axis, radians);
            tx.Commit();

            return Task.FromResult<object>(new { status = "ok", element_id = idVal, angle_degrees = degrees });
        }
    }
}
