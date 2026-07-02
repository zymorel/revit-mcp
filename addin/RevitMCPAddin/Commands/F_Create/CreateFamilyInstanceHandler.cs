// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.F_Create
{
    public class CreateFamilyInstanceHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            int familyTypeId = parameters["family_type_id"]?.Value<int>() ?? throw new ArgumentException("family_type_id requis.");
            var ip = parameters["insertion_point"] ?? throw new ArgumentException("insertion_point requis.");
            string levelName = parameters["level"]?.ToString() ?? throw new ArgumentException("level requis.");
            double rotationDeg = parameters["rotation"]?.Value<double>() ?? 0.0;

            var point = new XYZ(ip["x"]?.Value<double>() ?? 0, ip["y"]?.Value<double>() ?? 0, ip["z"]?.Value<double>() ?? 0);

            var symbol = doc.GetElement(new ElementId(familyTypeId)) as FamilySymbol
                ?? throw new Exception($"FamilySymbol id={familyTypeId} introuvable.");

            var level = new FilteredElementCollector(doc)
                .OfClass(typeof(Level))
                .Cast<Level>()
                .FirstOrDefault(l => l.Name.Equals(levelName, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception($"Level '{levelName}' introuvable.");

            using var tx = new Transaction(doc, "MCP: CreateFamilyInstance");
            tx.Start();

            if (!symbol.IsActive) symbol.Activate();

            var instance = doc.Create.NewFamilyInstance(point, symbol, level, StructuralType.NonStructural);

            if (Math.Abs(rotationDeg) > 0.001)
            {
                var axis = Line.CreateBound(point, point + XYZ.BasisZ);
                ElementTransformUtils.RotateElement(doc, instance.Id, axis, rotationDeg * Math.PI / 180.0);
            }

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                instance_id = instance.Id.Value,
                family_type = symbol.Name,
                level = level.Name,
                rotation_deg = rotationDeg
            });
        }
    }
}
