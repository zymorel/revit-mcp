// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.F_Create
{
    public class CreateWindowHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            int hostWallId = parameters["host_wall_id"]?.Value<int>() ?? throw new ArgumentException("host_wall_id requis.");
            var lp = parameters["location_point"] ?? throw new ArgumentException("location_point requis.");
            string familyTypeName = parameters["family_type"]?.ToString() ?? throw new ArgumentException("family_type requis.");
            string levelName = parameters["level"]?.ToString() ?? throw new ArgumentException("level requis.");
            double sillHeightM = parameters["sill_height"]?.Value<double>() ?? 0.9;

            var point = new XYZ(lp["x"]?.Value<double>() ?? 0, lp["y"]?.Value<double>() ?? 0, lp["z"]?.Value<double>() ?? 0);

            var hostWall = doc.GetElement(new ElementId(hostWallId)) as Wall
                ?? throw new Exception($"Wall id={hostWallId} introuvable.");

            var level = new FilteredElementCollector(doc)
                .OfClass(typeof(Level))
                .Cast<Level>()
                .FirstOrDefault(l => l.Name.Equals(levelName, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception($"Level '{levelName}' introuvable.");

            var symbol = new FilteredElementCollector(doc)
                .OfClass(typeof(FamilySymbol))
                .Cast<FamilySymbol>()
                .FirstOrDefault(s => s.Name.Equals(familyTypeName, StringComparison.OrdinalIgnoreCase)
                    && s.Category?.BuiltInCategory == BuiltInCategory.OST_Windows)
                ?? throw new Exception($"Window FamilySymbol '{familyTypeName}' introuvable.");

            using var tx = new Transaction(doc, "MCP: CreateWindow");
            tx.Start();

            if (!symbol.IsActive) symbol.Activate();

            var instance = doc.Create.NewFamilyInstance(point, symbol, hostWall, level, StructuralType.NonStructural);

            var sillParam = instance.get_Parameter(BuiltInParameter.INSTANCE_SILL_HEIGHT_PARAM);
            if (sillParam != null && !sillParam.IsReadOnly)
                sillParam.Set(sillHeightM / 0.3048);

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                window_id = instance.Id.Value,
                family_type = symbol.Name,
                host_wall_id = hostWallId,
                level = level.Name,
                sill_height_m = sillHeightM
            });
        }
    }
}
