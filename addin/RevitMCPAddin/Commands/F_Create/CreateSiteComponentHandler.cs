// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.F_Create
{
    public class CreateSiteComponentHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            int familyTypeId = parameters["family_type_id"]?.Value<int>() ?? throw new ArgumentException("family_type_id requis.");
            var ip = parameters["insertion_point"] ?? throw new ArgumentException("insertion_point requis.");

            var point = new XYZ(
                ip["x"]?.Value<double>() ?? 0,
                ip["y"]?.Value<double>() ?? 0,
                ip["z"]?.Value<double>() ?? 0
            );

            var symbol = doc.GetElement(new ElementId(familyTypeId)) as FamilySymbol
                ?? throw new Exception($"FamilySymbol id={familyTypeId} introuvable.");

            using var tx = new Transaction(doc, "MCP: CreateSiteComponent");
            tx.Start();

            if (!symbol.IsActive) symbol.Activate();

            var instance = doc.Create.NewFamilyInstance(point, symbol, StructuralType.NonStructural);

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                instance_id = instance.Id.Value,
                family_type = symbol.Name
            });
        }
    }
}
