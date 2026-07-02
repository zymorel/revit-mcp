// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.B_Elements
{
    public class SetElementParametersBulkHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var elements = parameters["elements"] as JArray
                ?? throw new ArgumentException("Paramètre 'elements' requis (tableau).");

            var updated = new List<object>();
            var errors  = new List<object>();

            using var tx = new Transaction(doc, "MCP: Bulk Set Parameters");
            tx.Start();

            foreach (var item in elements)
            {
                var idVal = item["id"]?.Value<long>();
                if (!idVal.HasValue) continue;
                var el    = doc.GetElement(new ElementId(idVal.Value));
                if (el == null) { errors.Add(new { id = idVal.Value, error = "Élément introuvable" }); continue; }

                var paramSet = item["params"] as JObject;
                if (paramSet == null) continue;

                foreach (var kv in paramSet)
                {
                    var param = el.LookupParameter(kv.Key);
                    if (param == null || param.IsReadOnly) continue;

                    try
                    {
                        var val = kv.Value?.ToString() ?? "";
                        switch (param.StorageType)
                        {
                            case StorageType.String:  param.Set(val); break;
                            case StorageType.Integer: param.Set(int.Parse(val)); break;
                            case StorageType.Double:  param.Set(double.Parse(val)); break;
                        }
                        updated.Add(new { id = idVal.Value, param = kv.Key, value = val });
                    }
                    catch (Exception ex)
                    {
                        errors.Add(new { id = idVal.Value, param = kv.Key, error = ex.Message });
                    }
                }
            }

            tx.Commit();
            return Task.FromResult<object>(new { updated_count = updated.Count, updated, errors });
        }
    }
}
