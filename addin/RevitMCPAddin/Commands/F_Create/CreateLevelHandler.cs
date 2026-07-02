// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.F_Create
{
    public class CreateLevelHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            string name = parameters["name"]?.ToString() ?? throw new ArgumentException("name requis.");
            double elevationM = parameters["elevation_m"]?.Value<double>() ?? throw new ArgumentException("elevation_m requis.");

            using var tx = new Transaction(doc, "MCP: CreateLevel");
            tx.Start();

            var level = Level.Create(doc, elevationM / 0.3048);
            level.Name = name;

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                level_id = level.Id.Value,
                name = level.Name,
                elevation_m = elevationM
            });
        }
    }
}
