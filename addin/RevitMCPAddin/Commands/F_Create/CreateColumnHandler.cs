// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.F_Create
{
    public class CreateColumnHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var ip = parameters["insertion_point"] ?? throw new ArgumentException("insertion_point requis.");
            string familyTypeName = parameters["family_type"]?.ToString() ?? throw new ArgumentException("family_type requis.");
            string levelName = parameters["level"]?.ToString() ?? throw new ArgumentException("level requis.");
            double heightM = parameters["height"]?.Value<double>() ?? 3.0;

            var point = new XYZ(
                ip["x"]?.Value<double>() ?? 0,
                ip["y"]?.Value<double>() ?? 0,
                ip["z"]?.Value<double>() ?? 0
            );

            var level = new FilteredElementCollector(doc)
                .OfClass(typeof(Level))
                .Cast<Level>()
                .FirstOrDefault(l => l.Name.Equals(levelName, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception($"Level '{levelName}' introuvable.");

            var symbol = new FilteredElementCollector(doc)
                .OfClass(typeof(FamilySymbol))
                .Cast<FamilySymbol>()
                .FirstOrDefault(s => s.Name.Equals(familyTypeName, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception($"FamilySymbol '{familyTypeName}' introuvable.");

            using var tx = new Transaction(doc, "MCP: CreateColumn");
            tx.Start();

            if (!symbol.IsActive) symbol.Activate();

            var instance = doc.Create.NewFamilyInstance(point, symbol, level, StructuralType.Column);

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                column_id = instance.Id.Value,
                family_type = symbol.Name,
                level = level.Name,
                height_m = heightM
            });
        }
    }
}
