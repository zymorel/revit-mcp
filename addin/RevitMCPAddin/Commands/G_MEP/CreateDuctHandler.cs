// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Mechanical;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.G_MEP
{
    public class CreateDuctHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var sp = parameters["start_point"] ?? throw new ArgumentException("start_point requis.");
            var ep = parameters["end_point"] ?? throw new ArgumentException("end_point requis.");
            string ductTypeName = parameters["duct_type"]?.ToString() ?? throw new ArgumentException("duct_type requis.");
            string systemTypeName = parameters["system_type"]?.ToString() ?? throw new ArgumentException("system_type requis.");
            string levelName = parameters["level"]?.ToString() ?? throw new ArgumentException("level requis.");

            var start = new XYZ(sp["x"]?.Value<double>() ?? 0, sp["y"]?.Value<double>() ?? 0, sp["z"]?.Value<double>() ?? 0);
            var end = new XYZ(ep["x"]?.Value<double>() ?? 0, ep["y"]?.Value<double>() ?? 0, ep["z"]?.Value<double>() ?? 0);

            var ductType = new FilteredElementCollector(doc)
                .OfClass(typeof(DuctType))
                .Cast<DuctType>()
                .FirstOrDefault(dt => dt.Name.Equals(ductTypeName, StringComparison.OrdinalIgnoreCase))
                ?? new FilteredElementCollector(doc).OfClass(typeof(DuctType)).Cast<DuctType>().FirstOrDefault()
                ?? throw new Exception("Aucun DuctType disponible.");

            var systemType = new FilteredElementCollector(doc)
                .OfClass(typeof(MEPSystemType))
                .Cast<MEPSystemType>()
                .FirstOrDefault(st => st.Name.Equals(systemTypeName, StringComparison.OrdinalIgnoreCase))
                ?? new FilteredElementCollector(doc).OfClass(typeof(MEPSystemType)).Cast<MEPSystemType>().FirstOrDefault()
                ?? throw new Exception("Aucun MEPSystemType disponible.");

            var level = new FilteredElementCollector(doc)
                .OfClass(typeof(Level))
                .Cast<Level>()
                .FirstOrDefault(l => l.Name.Equals(levelName, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception($"Level '{levelName}' introuvable.");

            using var tx = new Transaction(doc, "MCP: CreateDuct");
            tx.Start();

            var duct = Duct.Create(doc, systemType.Id, ductType.Id, level.Id, start, end);

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                duct_id = duct.Id.Value,
                duct_type = ductType.Name,
                system_type = systemType.Name,
                level = level.Name
            });
        }
    }
}
