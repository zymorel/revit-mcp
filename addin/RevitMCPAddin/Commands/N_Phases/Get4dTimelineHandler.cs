// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.N_Phases
{
    public class Get4dTimelineHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var phases = doc.Phases.Cast<Phase>().ToList();
            var allElements = new FilteredElementCollector(doc).WhereElementIsNotElementType().ToElements();

            var timeline = phases.Select((phase, idx) =>
            {
                var elements = allElements
                    .Where(el =>
                    {
                        var p = el.get_Parameter(BuiltInParameter.PHASE_CREATED);
                        return p != null && p.AsElementId() == phase.Id;
                    })
                    .Select(el => new { id = el.Id.Value, name = el.Name, category = el.Category?.Name })
                    .ToList();

                return new { sequence = idx + 1, phase = phase.Name, element_count = elements.Count, elements };
            }).ToList();

            return Task.FromResult<object>(new { total_phases = phases.Count, timeline });
        }
    }
}
