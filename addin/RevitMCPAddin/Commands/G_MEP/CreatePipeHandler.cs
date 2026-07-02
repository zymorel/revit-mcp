// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Mechanical;
using Autodesk.Revit.DB.Plumbing;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.G_MEP
{
    public class CreatePipeHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var sp = parameters["start_point"] ?? throw new ArgumentException("start_point requis.");
            var ep = parameters["end_point"] ?? throw new ArgumentException("end_point requis.");
            string pipeTypeName = parameters["pipe_type"]?.ToString() ?? throw new ArgumentException("pipe_type requis.");
            string systemTypeName = parameters["system_type"]?.ToString() ?? throw new ArgumentException("system_type requis.");
            string levelName = parameters["level"]?.ToString() ?? throw new ArgumentException("level requis.");

            var start = new XYZ(sp["x"]?.Value<double>() ?? 0, sp["y"]?.Value<double>() ?? 0, sp["z"]?.Value<double>() ?? 0);
            var end = new XYZ(ep["x"]?.Value<double>() ?? 0, ep["y"]?.Value<double>() ?? 0, ep["z"]?.Value<double>() ?? 0);

            var pipeType = new FilteredElementCollector(doc)
                .OfClass(typeof(PipeType))
                .Cast<PipeType>()
                .FirstOrDefault(pt => pt.Name.Equals(pipeTypeName, StringComparison.OrdinalIgnoreCase))
                ?? new FilteredElementCollector(doc).OfClass(typeof(PipeType)).Cast<PipeType>().FirstOrDefault()
                ?? throw new Exception("Aucun PipeType disponible.");

            var systemType = new FilteredElementCollector(doc)
                .OfClass(typeof(PipingSystemType))
                .Cast<PipingSystemType>()
                .FirstOrDefault(st => st.Name.Equals(systemTypeName, StringComparison.OrdinalIgnoreCase))
                ?? new FilteredElementCollector(doc).OfClass(typeof(PipingSystemType)).Cast<PipingSystemType>().FirstOrDefault()
                ?? throw new Exception("Aucun PipingSystemType disponible.");

            var level = new FilteredElementCollector(doc)
                .OfClass(typeof(Level))
                .Cast<Level>()
                .FirstOrDefault(l => l.Name.Equals(levelName, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception($"Level '{levelName}' introuvable.");

            using var tx = new Transaction(doc, "MCP: CreatePipe");
            tx.Start();

            var pipe = Pipe.Create(doc, systemType.Id, pipeType.Id, level.Id, start, end);

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                pipe_id = pipe.Id.Value,
                pipe_type = pipeType.Name,
                system_type = systemType.Name,
                level = level.Name
            });
        }
    }
}
