// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.I_Views
{
    public class CreateSectionViewHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var sp = parameters["start"] ?? throw new ArgumentException("start requis.");
            var ep = parameters["end"] ?? throw new ArgumentException("end requis.");
            double depth = parameters["depth"]?.Value<double>() ?? 5.0;
            string viewName = parameters["view_name"]?.ToString() ?? "Section";

            var start = new XYZ(sp["x"]?.Value<double>() ?? 0, sp["y"]?.Value<double>() ?? 0, sp["z"]?.Value<double>() ?? 0);
            var end = new XYZ(ep["x"]?.Value<double>() ?? 0, ep["y"]?.Value<double>() ?? 0, ep["z"]?.Value<double>() ?? 0);

            var viewFamilyType = new FilteredElementCollector(doc)
                .OfClass(typeof(ViewFamilyType))
                .Cast<ViewFamilyType>()
                .FirstOrDefault(vft => vft.ViewFamily == ViewFamily.Section)
                ?? throw new Exception("Aucun ViewFamilyType de type Section disponible.");

            XYZ dir = (end - start).Normalize();
            XYZ up = XYZ.BasisZ;
            XYZ right = dir.CrossProduct(up).Normalize();
            double length = start.DistanceTo(end);

            var sectionBox = new BoundingBoxXYZ();
            sectionBox.Transform = Transform.Identity;

            var mid = (start + end) / 2.0;
            sectionBox.Transform = Transform.CreateRotationAtPoint(XYZ.BasisZ, Math.Atan2(dir.Y, dir.X), mid);
            sectionBox.Min = new XYZ(-length / 2.0, -depth / 0.3048 / 2.0, start.Z - 1);
            sectionBox.Max = new XYZ(length / 2.0, depth / 0.3048 / 2.0, end.Z + 1);

            using var tx = new Transaction(doc, "MCP: CreateSectionView");
            tx.Start();

            var view = ViewSection.CreateDetail(doc, viewFamilyType.Id, sectionBox);
            view.Name = viewName;

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                view_id = view.Id.Value,
                view_name = view.Name
            });
        }
    }
}
