// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.B_Elements
{
    public class GetElementByIdHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var idVal = parameters["element_id"]?.Value<long>()
                ?? throw new ArgumentException("Paramètre 'element_id' requis.");

            var el = doc.GetElement(new ElementId(idVal));
            if (el == null) throw new Exception($"Élément {idVal} introuvable.");

            var bbox = el.get_BoundingBox(null);
            var paramList = new List<object>();
            foreach (Parameter p in el.Parameters)
            {
                paramList.Add(new
                {
                    name  = p.Definition.Name,
                    value = p.AsValueString() ?? p.AsString() ?? "",
                    type  = p.StorageType.ToString()
                });
            }

            return Task.FromResult<object>(new
            {
                id          = el.Id.Value,
                name        = el.Name,
                category    = el.Category?.Name,
                family      = (el as FamilyInstance)?.Symbol?.Family?.Name,
                type        = (el as FamilyInstance)?.Symbol?.Name,
                level       = doc.GetElement(el.LevelId)?.Name,
                parameters  = paramList,
                bounding_box = bbox != null ? new
                {
                    min = new { x = bbox.Min.X * 0.3048, y = bbox.Min.Y * 0.3048, z = bbox.Min.Z * 0.3048 },
                    max = new { x = bbox.Max.X * 0.3048, y = bbox.Max.Y * 0.3048, z = bbox.Max.Z * 0.3048 },
                } : null
            });
        }
    }
}
