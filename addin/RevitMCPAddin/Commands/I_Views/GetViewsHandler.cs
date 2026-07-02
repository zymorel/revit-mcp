// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.I_Views
{
    public class GetViewsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            string viewTypeFilter = parameters["view_type"]?.ToString();

            var views = new FilteredElementCollector(doc)
                .OfClass(typeof(View))
                .Cast<View>()
                .Where(v => !v.IsTemplate)
                .ToList();

            if (!string.IsNullOrEmpty(viewTypeFilter))
            {
                if (Enum.TryParse<ViewType>(viewTypeFilter, true, out var vt))
                    views = views.Where(v => v.ViewType == vt).ToList();
            }

            var result = views.Select(v => new
            {
                id = v.Id.Value,
                name = v.Name,
                type = v.ViewType.ToString(),
                scale = v.Scale
            }).ToList<object>();

            return Task.FromResult<object>(new
            {
                count = result.Count,
                views = result
            });
        }
    }
}
