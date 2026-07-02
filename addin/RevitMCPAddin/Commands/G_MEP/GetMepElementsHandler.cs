// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Mechanical;
using Autodesk.Revit.DB.Plumbing;
using Autodesk.Revit.DB.Electrical;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.G_MEP
{
    public class GetMepElementsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            string type = parameters["type"]?.ToString()?.ToLowerInvariant() ?? "duct";

            BuiltInCategory bic;
            switch (type)
            {
                case "duct":      bic = BuiltInCategory.OST_DuctCurves; break;
                case "pipe":      bic = BuiltInCategory.OST_PipeCurves; break;
                case "cable_tray": bic = BuiltInCategory.OST_CableTray; break;
                case "conduit":   bic = BuiltInCategory.OST_Conduit; break;
                case "equipment": bic = BuiltInCategory.OST_MechanicalEquipment; break;
                default:          bic = BuiltInCategory.OST_DuctCurves; break;
            }

            var elements = new FilteredElementCollector(doc)
                .OfCategory(bic)
                .WhereElementIsNotElementType()
                .ToElements();

            var result = elements.Select(el =>
            {
                string levelName = string.Empty;
                if (el.LevelId != null && el.LevelId != ElementId.InvalidElementId)
                {
                    var lev = doc.GetElement(el.LevelId) as Level;
                    levelName = lev?.Name ?? string.Empty;
                }
                var sysParam = el.get_Parameter(BuiltInParameter.RBS_DUCT_PIPE_SYSTEM_ABBREVIATION_PARAM)
                    ?? el.get_Parameter(BuiltInParameter.RBS_SYSTEM_NAME_PARAM);
                return new
                {
                    id = el.Id.Value,
                    name = el.Name,
                    level = levelName,
                    system_name = sysParam?.AsString() ?? string.Empty
                };
            }).ToList<object>();

            return Task.FromResult<object>(new
            {
                type,
                count = result.Count,
                elements = result
            });
        }
    }
}
