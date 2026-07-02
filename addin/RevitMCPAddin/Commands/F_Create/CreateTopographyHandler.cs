// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.F_Create
{
    public class CreateTopographyHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var pointsArr = parameters["points"] as JArray
                ?? throw new ArgumentException("points requis.");

            var xyzPoints = pointsArr.Select(p => new XYZ(
                p["x"]?.Value<double>() ?? 0,
                p["y"]?.Value<double>() ?? 0,
                p["z"]?.Value<double>() ?? 0
            )).ToList();

            using var tx = new Transaction(doc, "MCP: CreateTopography");
            tx.Start();

            var topo = TopographySurface.Create(doc, xyzPoints);

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                topography_id = topo.Id.Value,
                point_count = xyzPoints.Count
            });
        }
    }
}
