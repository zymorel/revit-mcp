// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.B_Elements
{
    public class GetElementParametersHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var idVal = parameters["element_id"]?.Value<long>()
                ?? throw new ArgumentException("Paramètre 'element_id' requis.");

            var el = doc.GetElement(new ElementId(idVal));
            if (el == null) throw new Exception($"Élément {idVal} introuvable.");

            var result = new List<object>();
            foreach (Parameter p in el.Parameters)
            {
                result.Add(new
                {
                    name         = p.Definition.Name,
                    value        = p.AsValueString() ?? p.AsString() ?? "",
                    type         = p.StorageType.ToString(),
                    is_read_only = p.IsReadOnly,
                    group        = LabelUtils.GetLabelForGroup(p.Definition.GetGroupTypeId())
                });
            }

            return Task.FromResult<object>(result);
        }
    }
}
