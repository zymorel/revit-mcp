// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Mechanical;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.G_MEP
{
    public class GetMepSystemsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var systems = new FilteredElementCollector(doc)
                .OfClass(typeof(MEPSystem))
                .Cast<MEPSystem>()
                .Select(s => new
                {
                    id = s.Id.Value,
                    name = s.Name,
                    type = s.GetType().Name,
                    element_count = s.Elements?.Size ?? 0
                })
                .ToList<object>();

            return Task.FromResult<object>(new
            {
                count = systems.Count,
                systems
            });
        }
    }
}
