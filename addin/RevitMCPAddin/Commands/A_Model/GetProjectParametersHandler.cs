// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.A_Model
{
    public class GetProjectParametersHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var pi = doc.ProjectInformation;
            var result = new List<object>();

            foreach (Parameter p in pi.Parameters)
            {
                result.Add(new
                {
                    name        = p.Definition.Name,
                    value       = GetParamValue(p),
                    type        = p.StorageType.ToString(),
                    is_read_only = p.IsReadOnly,
                    group       = LabelUtils.GetLabelForGroup(p.Definition.GetGroupTypeId())
                });
            }

            return Task.FromResult<object>(result);
        }

        private static string GetParamValue(Parameter p)
        {
            return p.StorageType switch
            {
                StorageType.String  => p.AsString() ?? "",
                StorageType.Integer => p.AsInteger().ToString(),
                StorageType.Double  => p.AsDouble().ToString("F4"),
                StorageType.ElementId => p.AsElementId()?.Value.ToString() ?? "-1",
                _ => ""
            };
        }
    }
}
