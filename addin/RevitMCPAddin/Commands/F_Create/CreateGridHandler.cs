// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.F_Create
{
    public class CreateGridHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var sp = parameters["start_point"] ?? throw new ArgumentException("start_point requis.");
            var ep = parameters["end_point"] ?? throw new ArgumentException("end_point requis.");
            string name = parameters["name"]?.ToString() ?? throw new ArgumentException("name requis.");

            var start = new XYZ(sp["x"]?.Value<double>() ?? 0, sp["y"]?.Value<double>() ?? 0, sp["z"]?.Value<double>() ?? 0);
            var end = new XYZ(ep["x"]?.Value<double>() ?? 0, ep["y"]?.Value<double>() ?? 0, ep["z"]?.Value<double>() ?? 0);

            using var tx = new Transaction(doc, "MCP: CreateGrid");
            tx.Start();

            var grid = Grid.Create(doc, Line.CreateBound(start, end));
            grid.Name = name;

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                grid_id = grid.Id.Value,
                name = grid.Name
            });
        }
    }
}
