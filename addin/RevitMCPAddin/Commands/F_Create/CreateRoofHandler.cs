// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.F_Create
{
    public class CreateRoofHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var boundaryPointsArr = parameters["boundary_points"] as JArray
                ?? throw new ArgumentException("boundary_points requis.");
            string roofTypeName = parameters["roof_type"]?.ToString() ?? throw new ArgumentException("roof_type requis.");
            string levelName = parameters["level"]?.ToString() ?? throw new ArgumentException("level requis.");

            var level = new FilteredElementCollector(doc)
                .OfClass(typeof(Level))
                .Cast<Level>()
                .FirstOrDefault(l => l.Name.Equals(levelName, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception($"Level '{levelName}' introuvable.");

            var roofType = new FilteredElementCollector(doc)
                .OfClass(typeof(RoofType))
                .Cast<RoofType>()
                .FirstOrDefault(rt => rt.Name.Equals(roofTypeName, StringComparison.OrdinalIgnoreCase))
                ?? new FilteredElementCollector(doc).OfClass(typeof(RoofType)).Cast<RoofType>().FirstOrDefault()
                ?? throw new Exception("Aucun RoofType disponible.");

            var footPrint = new CurveArray();
            for (int i = 0; i < boundaryPointsArr.Count; i++)
            {
                var p1 = boundaryPointsArr[i];
                var p2 = boundaryPointsArr[(i + 1) % boundaryPointsArr.Count];
                var pt1 = new XYZ(p1["x"]?.Value<double>() ?? 0, p1["y"]?.Value<double>() ?? 0, p1["z"]?.Value<double>() ?? 0);
                var pt2 = new XYZ(p2["x"]?.Value<double>() ?? 0, p2["y"]?.Value<double>() ?? 0, p2["z"]?.Value<double>() ?? 0);
                footPrint.Append(Line.CreateBound(pt1, pt2));
            }

            ModelCurveArray roofEavesCurveArray = new ModelCurveArray();

            using var tx = new Transaction(doc, "MCP: CreateRoof");
            tx.Start();

#pragma warning disable CS0618
            var roof = doc.Create.NewFootPrintRoof(footPrint, level, roofType, out roofEavesCurveArray);
#pragma warning restore CS0618

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                roof_id = roof.Id.Value,
                roof_type = roofType.Name,
                level = level.Name
            });
        }
    }
}
