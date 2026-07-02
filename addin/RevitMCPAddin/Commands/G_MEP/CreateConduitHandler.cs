// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Electrical;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.G_MEP
{
    public class CreateConduitHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var sp = parameters["start_point"] ?? throw new ArgumentException("start_point requis.");
            var ep = parameters["end_point"] ?? throw new ArgumentException("end_point requis.");
            string conduitTypeName = parameters["conduit_type"]?.ToString() ?? throw new ArgumentException("conduit_type requis.");
            string levelName = parameters["level"]?.ToString() ?? throw new ArgumentException("level requis.");

            var start = new XYZ(sp["x"]?.Value<double>() ?? 0, sp["y"]?.Value<double>() ?? 0, sp["z"]?.Value<double>() ?? 0);
            var end = new XYZ(ep["x"]?.Value<double>() ?? 0, ep["y"]?.Value<double>() ?? 0, ep["z"]?.Value<double>() ?? 0);

            var conduitType = new FilteredElementCollector(doc)
                .OfClass(typeof(ConduitType))
                .Cast<ConduitType>()
                .FirstOrDefault(ct => ct.Name.Equals(conduitTypeName, StringComparison.OrdinalIgnoreCase))
                ?? new FilteredElementCollector(doc).OfClass(typeof(ConduitType)).Cast<ConduitType>().FirstOrDefault()
                ?? throw new Exception("Aucun ConduitType disponible.");

            var level = new FilteredElementCollector(doc)
                .OfClass(typeof(Level))
                .Cast<Level>()
                .FirstOrDefault(l => l.Name.Equals(levelName, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception($"Level '{levelName}' introuvable.");

            using var tx = new Transaction(doc, "MCP: CreateConduit");
            tx.Start();

            var conduit = Conduit.Create(doc, conduitType.Id, start, end, level.Id);

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                conduit_id = conduit.Id.Value,
                conduit_type = conduitType.Name,
                level = level.Name
            });
        }
    }
}
