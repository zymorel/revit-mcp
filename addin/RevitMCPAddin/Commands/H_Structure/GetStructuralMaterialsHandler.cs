// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.H_Structure
{
    public class GetStructuralMaterialsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var materials = new FilteredElementCollector(doc)
                .OfClass(typeof(Material))
                .Cast<Material>()
                .ToList();

            var result = new List<object>();
            foreach (var mat in materials)
            {
                var structAssetId = mat.StructuralAssetId;
                if (structAssetId == null || structAssetId == ElementId.InvalidElementId) continue;

                var asset = doc.GetElement(structAssetId) as PropertySetElement;
                string structClass = string.Empty;
                if (asset != null)
                {
                    var param = asset.get_Parameter(BuiltInParameter.PHY_MATERIAL_PARAM_CLASS);
                    structClass = param?.AsValueString() ?? string.Empty;
                }

                result.Add(new
                {
                    id = mat.Id.Value,
                    name = mat.Name,
                    structural_class = structClass
                });
            }

            return Task.FromResult<object>(new
            {
                count = result.Count,
                materials = result
            });
        }
    }
}
