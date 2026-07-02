// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.B_Elements
{
    public class MirrorElementHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var idVal = parameters["element_id"]?.Value<long>() ?? throw new ArgumentException("element_id requis.");
            var axis  = parameters["axis"]?.ToString() ?? "X";

            var el = doc.GetElement(new ElementId(idVal)) ?? throw new Exception($"Élément {idVal} introuvable.");

            var plane = axis.ToUpper() switch
            {
                "X" => Plane.CreateByNormalAndOrigin(XYZ.BasisX, XYZ.Zero),
                "Y" => Plane.CreateByNormalAndOrigin(XYZ.BasisY, XYZ.Zero),
                _   => Plane.CreateByNormalAndOrigin(XYZ.BasisX, XYZ.Zero)
            };

            using var tx = new Transaction(doc, "MCP: Mirror Element");
            tx.Start();
            ElementTransformUtils.MirrorElement(doc, el.Id, plane);
            tx.Commit();

            return Task.FromResult<object>(new
            {
                status     = "ok",
                element_id = idVal,
                axis
            });
        }
    }
}
