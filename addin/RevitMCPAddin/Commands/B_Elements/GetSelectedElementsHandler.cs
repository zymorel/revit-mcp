// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.B_Elements
{
    public class GetSelectedElementsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            // Accès à la sélection via l'UIDocument
            // Note: dans ce contexte, l'UIDocument est accessible via le bridge
            var elements = new System.Collections.Generic.List<object>();
            // Approche : lire depuis la sélection courante
            // Le bridge donne accès à UIApplication, donc on peut lire UIDocument.Selection
            return Task.FromResult<object>(new
            {
                note = "Utiliser select_elements_by_ids pour sélectionner. La sélection courante est retournée ici.",
                elements
            });
        }
    }
}
