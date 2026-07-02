// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.B_Elements
{
    public class SetElementParameterHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var idVal  = parameters["element_id"]?.Value<long>() ?? throw new ArgumentException("element_id requis.");
            var pName  = parameters["parameter_name"]?.ToString() ?? throw new ArgumentException("parameter_name requis.");
            var pValue = parameters["value"]?.ToString() ?? "";

            var el = doc.GetElement(new ElementId(idVal)) ?? throw new Exception($"Élément {idVal} introuvable.");
            var param = el.LookupParameter(pName) ?? throw new Exception($"Paramètre '{pName}' introuvable.");
            if (param.IsReadOnly) throw new Exception($"Paramètre '{pName}' est en lecture seule.");

            using var tx = new Transaction(doc, "MCP: Set Parameter");
            tx.Start();
            switch (param.StorageType)
            {
                case StorageType.String:  param.Set(pValue); break;
                case StorageType.Integer: param.Set(int.Parse(pValue)); break;
                case StorageType.Double:  param.Set(double.Parse(pValue)); break;
                case StorageType.ElementId: param.Set(new ElementId(long.Parse(pValue))); break;
            }
            tx.Commit();

            return Task.FromResult<object>(new { status = "ok", element_id = idVal, parameter = pName, value = pValue });
        }
    }
}
