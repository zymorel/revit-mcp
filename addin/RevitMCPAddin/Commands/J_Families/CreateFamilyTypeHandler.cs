// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.J_Families
{
    public class CreateFamilyTypeHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var sourceId  = parameters["source_type_id"]?.Value<long>() ?? throw new ArgumentException("source_type_id requis.");
            var newName   = parameters["new_type_name"]?.ToString() ?? throw new ArgumentException("new_type_name requis.");
            var paramDict = parameters["parameters"] as JObject ?? new JObject();

            var source = doc.GetElement(new ElementId(sourceId)) as ElementType
                ?? throw new Exception($"Type {sourceId} introuvable.");

            using var tx = new Transaction(doc, "MCP: Create Family Type");
            tx.Start();
            var newType = source.Duplicate(newName);
            foreach (var kv in paramDict)
            {
                var p = newType.LookupParameter(kv.Key);
                if (p != null && !p.IsReadOnly)
                {
                    var val = kv.Value?.ToString() ?? "";
                    if (p.StorageType == StorageType.String) p.Set(val);
                    else if (p.StorageType == StorageType.Double && double.TryParse(val, out var d)) p.Set(d);
                    else if (p.StorageType == StorageType.Integer && int.TryParse(val, out var i)) p.Set(i);
                }
            }
            tx.Commit();

            return Task.FromResult<object>(new { status = "ok", new_type_id = newType.Id.Value, name = newType.Name });
        }
    }
}
