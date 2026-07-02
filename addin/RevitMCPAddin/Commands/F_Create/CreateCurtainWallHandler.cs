// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.F_Create
{
    public class CreateCurtainWallHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var sp = parameters["start"] ?? throw new ArgumentException("start requis.");
            var ep = parameters["end"] ?? throw new ArgumentException("end requis.");
            string levelName = parameters["level"]?.ToString() ?? throw new ArgumentException("level requis.");
            double heightM = parameters["height"]?.Value<double>() ?? throw new ArgumentException("height requis.");
            string wallTypeName = parameters["wall_type"]?.ToString();
            double uGridSpacingM = parameters["u_grid_spacing"]?.Value<double>() ?? 0;
            double vGridSpacingM = parameters["v_grid_spacing"]?.Value<double>() ?? 0;

            var start = new XYZ(sp["x"]?.Value<double>() ?? 0, sp["y"]?.Value<double>() ?? 0, sp["z"]?.Value<double>() ?? 0);
            var end = new XYZ(ep["x"]?.Value<double>() ?? 0, ep["y"]?.Value<double>() ?? 0, ep["z"]?.Value<double>() ?? 0);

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
                    .FirstOrDefault(wt => wt.Name.Equals(wallTypeName, StringComparison.OrdinalIgnoreCase)
                        && wt.Kind == WallKind.Curtain);
            }
            if (wallType == null)
            {
                wallType = new FilteredElementCollector(doc)
                    .OfClass(typeof(WallType))
                    .Cast<WallType>()
                    .FirstOrDefault(wt => wt.Kind == WallKind.Curtain)
                    ?? new FilteredElementCollector(doc).OfClass(typeof(WallType)).Cast<WallType>().First();
            }

            var curve = Line.CreateBound(start, end);
            double heightFt = heightM / 0.3048;

            using var tx = new Transaction(doc, "MCP: CreateCurtainWall");
            tx.Start();

            var wall = Wall.Create(doc, curve, wallType.Id, level.Id, heightFt, 0, false, false);

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                wall_id = wall.Id.Value,
                wall_type = wallType.Name,
                level = level.Name,
                height_m = heightM,
                u_grid_spacing_m = uGridSpacingM,
                v_grid_spacing_m = vGridSpacingM,
                note = "Pour ajouter des CurtainGridLines, utilisez CurtainGrid.AddGridLine après la création."
            });
        }
    }
}
