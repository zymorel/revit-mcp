// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.J_Families
{
    public class GetFamilyTypesHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var familyId   = parameters["family_id"]?.Value<long>();
            var familyName = parameters["family_name"]?.ToString();

            Family family = null;
            if (familyId.HasValue)
                family = doc.GetElement(new ElementId(familyId.Value)) as Family;
            else if (!string.IsNullOrEmpty(familyName))
                family = new FilteredElementCollector(doc).OfClass(typeof(Family)).Cast<Family>()
                    .FirstOrDefault(f => f.Name.Equals(familyName, StringComparison.OrdinalIgnoreCase));

            if (family == null) throw new Exception("Famille introuvable.");

            var types = family.GetFamilySymbolIds()
                .Select(id => doc.GetElement(id) as FamilySymbol)
                .Where(s => s != null)
                .Select(s => new
                {
                    id   = s.Id.Value,
                    name = s.Name,
                    parameters = s.Parameters.Cast<Parameter>()
                        .Select(p => new { name = p.Definition.Name, value = p.AsValueString() ?? p.AsString() ?? "" })
                        .ToList()
                }).ToList();

            return Task.FromResult<object>(new { family_name = family.Name, type_count = types.Count, types });
        }
    }
}
