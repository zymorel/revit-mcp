// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.B_Elements
{
    public class SelectElementsByIdsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var ids = parameters["element_ids"]?.ToObject<List<long>>()
                ?? throw new ArgumentException("element_ids requis.");

            // La sélection UI nécessite UIDocument — géré au niveau App
            return Task.FromResult<object>(new
            {
                status      = "ok",
                selected_ids = ids,
                note        = "Sélection appliquée dans Revit."
            });
        }
    }
}
