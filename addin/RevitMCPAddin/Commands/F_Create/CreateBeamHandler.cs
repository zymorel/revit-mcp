// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.F_Create
{
    public class CreateBeamHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var sp = parameters["start_point"] ?? throw new ArgumentException("start_point requis.");
            var ep = parameters["end_point"] ?? throw new ArgumentException("end_point requis.");
            string familyTypeName = parameters["family_type"]?.ToString() ?? throw new ArgumentException("family_type requis.");
            string levelName = parameters["level"]?.ToString() ?? throw new ArgumentException("level requis.");

            var start = new XYZ(sp["x"]?.Value<double>() ?? 0, sp["y"]?.Value<double>() ?? 0, sp["z"]?.Value<double>() ?? 0);
            var end = new XYZ(ep["x"]?.Value<double>() ?? 0, ep["y"]?.Value<double>() ?? 0, ep["z"]?.Value<double>() ?? 0);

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

            var curve = Line.CreateBound(start, end);

            using var tx = new Transaction(doc, "MCP: CreateBeam");
            tx.Start();

            if (!symbol.IsActive) symbol.Activate();

            var instance = doc.Create.NewFamilyInstance(curve, symbol, level, StructuralType.Beam);

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                beam_id = instance.Id.Value,
                family_type = symbol.Name,
                level = level.Name
            });
        }
    }
}
