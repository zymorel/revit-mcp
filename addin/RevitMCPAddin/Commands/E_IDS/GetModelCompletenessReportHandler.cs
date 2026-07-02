// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.E_IDS
{
    public class GetModelCompletenessReportHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var warnings = doc.GetWarnings();
            int warningCount = warnings.Count;

            var allElements = new FilteredElementCollector(doc)
                .WhereElementIsNotElementType()
                .ToElements();

            var noCategory = allElements.Where(e => e.Category == null).Select(e => e.Id.Value).ToList();

            var levels = new FilteredElementCollector(doc)
                .OfClass(typeof(Level))
                .Cast<Level>()
                .ToList();

            var levelsWithElements = new HashSet<ElementId>();
            foreach (var el in allElements)
            {
                if (el.LevelId != null && el.LevelId != ElementId.InvalidElementId)
                    levelsWithElements.Add(el.LevelId);
            }

            var levelsWithoutElements = levels
                .Where(l => !levelsWithElements.Contains(l.Id))
                .Select(l => new { id = l.Id.Value, name = l.Name })
                .ToList<object>();

            return Task.FromResult<object>(new
            {
                warnings_count = warningCount,
                elements_without_category_count = noCategory.Count,
                elements_without_category_ids = noCategory,
                levels_count = levels.Count,
                levels_without_elements_count = levelsWithoutElements.Count,
                levels_without_elements = levelsWithoutElements,
                report_date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            });
        }
    }
}
