// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.J_Families
{
    public class GetFamilyTypeParametersHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var typeId = parameters["family_type_id"]?.Value<long>() ?? throw new ArgumentException("family_type_id requis.");
            var symbol = doc.GetElement(new ElementId(typeId)) as FamilySymbol
                ?? throw new Exception($"FamilySymbol {typeId} introuvable.");

            var paramList = symbol.Parameters.Cast<Parameter>()
                .Select(p => new
                {
                    name         = p.Definition.Name,
                    value        = p.AsValueString() ?? p.AsString() ?? "",
                    type         = p.StorageType.ToString(),
                    is_read_only = p.IsReadOnly
                }).ToList();

            return Task.FromResult<object>(new { family_type_id = typeId, name = symbol.Name, parameters = paramList });
        }
    }
}
