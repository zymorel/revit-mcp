// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.F_Create
{
    public class CreateFloorHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var boundaryPointsArr = parameters["boundary_points"] as JArray
                ?? throw new ArgumentException("boundary_points requis.");
            string floorTypeName = parameters["floor_type"]?.ToString() ?? throw new ArgumentException("floor_type requis.");
            string levelName = parameters["level"]?.ToString() ?? throw new ArgumentException("level requis.");
            bool isStructural = parameters["is_structural"]?.Value<bool>() ?? false;

            var level = new FilteredElementCollector(doc)
                .OfClass(typeof(Level))
                .Cast<Level>()
                .FirstOrDefault(l => l.Name.Equals(levelName, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception($"Level '{levelName}' introuvable.");

            var floorType = new FilteredElementCollector(doc)
                .OfClass(typeof(FloorType))
                .Cast<FloorType>()
                .FirstOrDefault(ft => ft.Name.Equals(floorTypeName, StringComparison.OrdinalIgnoreCase))
                ?? new FilteredElementCollector(doc).OfClass(typeof(FloorType)).Cast<FloorType>().FirstOrDefault()
                ?? throw new Exception("Aucun FloorType disponible.");

            var curveLoop = new CurveLoop();
            for (int i = 0; i < boundaryPointsArr.Count; i++)
            {
                var p1 = boundaryPointsArr[i];
                var p2 = boundaryPointsArr[(i + 1) % boundaryPointsArr.Count];
                var pt1 = new XYZ(p1["x"]?.Value<double>() ?? 0, p1["y"]?.Value<double>() ?? 0, p1["z"]?.Value<double>() ?? 0);
                var pt2 = new XYZ(p2["x"]?.Value<double>() ?? 0, p2["y"]?.Value<double>() ?? 0, p2["z"]?.Value<double>() ?? 0);
                curveLoop.Append(Line.CreateBound(pt1, pt2));
            }

            using var tx = new Transaction(doc, "MCP: CreateFloor");
            tx.Start();

            var floor = Floor.Create(doc, new System.Collections.Generic.List<CurveLoop> { curveLoop }, floorType.Id, level.Id);

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                floor_id = floor.Id.Value,
                floor_type = floorType.Name,
                level = level.Name
            });
        }
    }
}
