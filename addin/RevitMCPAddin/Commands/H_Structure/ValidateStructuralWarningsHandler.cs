// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.H_Structure
{
    public class ValidateStructuralWarningsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var allWarnings = doc.GetWarnings();

            var structuralKeywords = new[] { "struct", "column", "beam", "floor", "wall", "frame", "rebar", "analytical" };

            var structuralWarnings = allWarnings
                .Where(w =>
                {
                    var desc = w.GetDescriptionText()?.ToLowerInvariant() ?? string.Empty;
                    return structuralKeywords.Any(kw => desc.Contains(kw));
                })
                .Select(w => new
                {
                    description = w.GetDescriptionText(),
                    failing_elements = w.GetFailingElements().Select(eid => eid.Value).ToList(),
                    additional_elements = w.GetAdditionalElements().Select(eid => eid.Value).ToList()
                })
                .ToList<object>();

            return Task.FromResult<object>(new
            {
                total_warnings = allWarnings.Count,
                structural_warnings_count = structuralWarnings.Count,
                structural_warnings = structuralWarnings
            });
        }
    }
}
