// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.H_Structure
{
    public class GetStructuralElementsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var categories = new[]
            {
                BuiltInCategory.OST_StructuralColumns,
                BuiltInCategory.OST_StructuralFraming,
                BuiltInCategory.OST_Floors
            };

            var result = new List<object>();
            foreach (var bic in categories)
            {
                var elements = new FilteredElementCollector(doc)
                    .OfCategory(bic)
                    .WhereElementIsNotElementType()
                    .ToElements();

                foreach (var el in elements)
                {
                    string levelName = string.Empty;
                    if (el.LevelId != null && el.LevelId != ElementId.InvalidElementId)
                    {
                        var lev = doc.GetElement(el.LevelId) as Level;
                        levelName = lev?.Name ?? string.Empty;
                    }
                    result.Add(new
                    {
                        id = el.Id.Value,
                        name = el.Name,
                        category = el.Category?.Name ?? string.Empty,
                        level = levelName
                    });
                }
            }

            return Task.FromResult<object>(new
            {
                count = result.Count,
                elements = result
            });
        }
    }
}
