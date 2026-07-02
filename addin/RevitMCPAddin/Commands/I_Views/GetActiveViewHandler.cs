// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.I_Views
{
    public class GetActiveViewHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var view = doc.ActiveView;
            if (view == null)
                return Task.FromResult<object>(new { error = "Aucune vue active." });

            return Task.FromResult<object>(new
            {
                id = view.Id.Value,
                name = view.Name,
                type = view.ViewType.ToString(),
                scale = view.Scale,
                is_template = view.IsTemplate,
                detail_level = view.DetailLevel.ToString()
            });
        }
    }
}
