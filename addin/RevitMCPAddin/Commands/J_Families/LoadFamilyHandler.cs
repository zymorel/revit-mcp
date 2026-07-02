// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.J_Families
{
    public class LoadFamilyHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var rfaPath = parameters["rfa_path"]?.ToString() ?? throw new ArgumentException("rfa_path requis.");
            if (!System.IO.File.Exists(rfaPath)) throw new Exception($"Fichier introuvable: {rfaPath}");

            using var tx = new Transaction(doc, "MCP: Load Family");
            tx.Start();
            doc.LoadFamily(rfaPath, out Family family);
            tx.Commit();

            if (family == null) throw new Exception("Chargement de famille échoué.");
            return Task.FromResult<object>(new
            {
                status     = "ok",
                family_id  = family.Id.Value,
                name       = family.Name,
                type_count = family.GetFamilySymbolIds().Count
            });
        }
    }
}
