// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.I_Views
{
    public class ApplyViewTemplateHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var viewId     = parameters["view_id"]?.Value<long>() ?? throw new ArgumentException("view_id requis.");
            var templateId = parameters["template_id"]?.Value<long>() ?? throw new ArgumentException("template_id requis.");

            var view = doc.GetElement(new ElementId(viewId)) as View ?? throw new Exception("Vue introuvable.");

            using var tx = new Transaction(doc, "MCP: Apply View Template");
            tx.Start();
            view.ViewTemplateId = new ElementId(templateId);
            tx.Commit();

            return Task.FromResult<object>(new { status = "ok", view_id = viewId, template_id = templateId });
        }
    }
}
