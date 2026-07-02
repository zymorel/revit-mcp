// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.F_Create
{
    public class CreateWallHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var sp = parameters["start_point"] ?? throw new ArgumentException("start_point requis.");
            var ep = parameters["end_point"] ?? throw new ArgumentException("end_point requis.");
            double heightM = parameters["height"]?.Value<double>() ?? throw new ArgumentException("height requis.");
            string levelName = parameters["level"]?.ToString() ?? throw new ArgumentException("level requis.");
            string wallTypeName = parameters["wall_type"]?.ToString();
            bool isStructural = parameters["is_structural"]?.Value<bool>() ?? false;

            var start = new XYZ(
                sp["x"]?.Value<double>() ?? 0,
                sp["y"]?.Value<double>() ?? 0,
                sp["z"]?.Value<double>() ?? 0
            );
            var end = new XYZ(
                ep["x"]?.Value<double>() ?? 0,
                ep["y"]?.Value<double>() ?? 0,
                ep["z"]?.Value<double>() ?? 0
            );

            var level = new FilteredElementCollector(doc)
                .OfClass(typeof(Level))
                .Cast<Level>()
                .FirstOrDefault(l => l.Name.Equals(levelName, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception($"Level '{levelName}' introuvable.");

            WallType wallType = null;
            if (!string.IsNullOrEmpty(wallTypeName))
            {
                wallType = new FilteredElementCollector(doc)
                    .OfClass(typeof(WallType))
                    .Cast<WallType>()
                    .FirstOrDefault(wt => wt.Name.Equals(wallTypeName, StringComparison.OrdinalIgnoreCase));
            }
            if (wallType == null)
            {
                wallType = new FilteredElementCollector(doc)
                    .OfClass(typeof(WallType))
                    .Cast<WallType>()
                    .FirstOrDefault()
                    ?? throw new Exception("Aucun WallType disponible.");
            }

            var curve = Line.CreateBound(start, end);
            double heightFt = heightM / 0.3048;

            using var tx = new Transaction(doc, "MCP: CreateWall");
            tx.Start();

            var wall = Wall.Create(doc, curve, wallType.Id, level.Id, heightFt, 0, false, isStructural);

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                wall_id = wall.Id.Value,
                wall_type = wallType.Name,
                level = level.Name,
                height_m = heightM
            });
        }
    }
}
