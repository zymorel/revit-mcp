// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.R_bSDD
{
    public class BsddApplyClassificationHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var idVal      = parameters["element_id"]?.Value<long>() ?? throw new ArgumentException("element_id requis.");
            var classUri   = parameters["class_uri"]?.ToString() ?? throw new ArgumentException("class_uri requis.");
            var classLabel = parameters["classification_name"]?.ToString() ?? classUri;

            var el = doc.GetElement(new ElementId(idVal)) ?? throw new Exception($"Élément {idVal} introuvable.");

            using var tx = new Transaction(doc, "MCP: Apply bSDD Classification");
            tx.Start();

            // Écrire dans les paramètres Classification Code et Classification Name
            var codeParam  = el.LookupParameter("Classification Code");
            var labelParam = el.LookupParameter("Classification Name");

            if (codeParam != null && !codeParam.IsReadOnly)   codeParam.Set(classUri);
            if (labelParam != null && !labelParam.IsReadOnly) labelParam.Set(classLabel);

            // Aussi via IfcExportAs si disponible
            var ifcParam = el.LookupParameter("IfcExportAs");
            if (ifcParam != null && !ifcParam.IsReadOnly) ifcParam.Set(classLabel);

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status              = "ok",
                element_id          = idVal,
                classification_uri  = classUri,
                classification_name = classLabel
            });
        }
    }
}
