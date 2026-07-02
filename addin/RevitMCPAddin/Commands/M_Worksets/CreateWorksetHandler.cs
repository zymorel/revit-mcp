// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.M_Worksets
{
    public class CreateWorksetHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var name = parameters["name"]?.ToString() ?? throw new ArgumentException("name requis.");
            if (!doc.IsWorkshared) throw new Exception("Le modèle n'est pas en mode collaboratif.");

            using var tx = new Transaction(doc, "MCP: Create Workset");
            tx.Start();
            var ws = Workset.Create(doc, name);
            tx.Commit();

            return Task.FromResult<object>(new { status = "ok", workset_id = ws.Id.IntegerValue, name = ws.Name });
        }
    }
}
