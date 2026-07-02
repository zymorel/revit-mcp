// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.J_Families
{
    public class GetFamiliesHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var categoryFilter = parameters["category"]?.ToString();

            var families = new FilteredElementCollector(doc)
                .OfClass(typeof(Family))
                .Cast<Family>()
                .Where(f => string.IsNullOrEmpty(categoryFilter) ||
                    (f.FamilyCategory?.Name.Contains(categoryFilter, StringComparison.OrdinalIgnoreCase) ?? false))
                .Select(f => new
                {
                    id         = f.Id.Value,
                    name       = f.Name,
                    category   = f.FamilyCategory?.Name ?? "",
                    type_count = f.GetFamilySymbolIds().Count,
                    is_in_place = f.IsInPlace
                }).ToList();

            return Task.FromResult<object>(new { count = families.Count, families });
        }
    }
}
