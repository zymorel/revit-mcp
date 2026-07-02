// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.I_Views
{
    public class SetActiveViewHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            int viewId = parameters["view_id"]?.Value<int>() ?? throw new ArgumentException("view_id requis.");

            var view = doc.GetElement(new ElementId(viewId)) as View
                ?? throw new Exception($"View id={viewId} introuvable.");

            return Task.FromResult<object>(new
            {
                status = "ok",
                view_id = viewId,
                view_name = view.Name,
                note = "Pour activer la vue, utiliser UIDocument.ActiveView = view depuis le contexte UI."
            });
        }
    }
}
