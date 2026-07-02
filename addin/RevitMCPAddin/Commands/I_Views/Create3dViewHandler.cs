// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.I_Views
{
    public class Create3dViewHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            string viewName = parameters["view_name"]?.ToString() ?? "3D View";

            var viewFamilyType = new FilteredElementCollector(doc)
                .OfClass(typeof(ViewFamilyType))
                .Cast<ViewFamilyType>()
                .FirstOrDefault(vft => vft.ViewFamily == ViewFamily.ThreeDimensional)
                ?? throw new Exception("Aucun ViewFamilyType de type 3D disponible.");

            using var tx = new Transaction(doc, "MCP: Create3dView");
            tx.Start();

            var view = View3D.CreateIsometric(doc, viewFamilyType.Id);
            view.Name = viewName;

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                view_id = view.Id.Value,
                view_name = view.Name
            });
        }
    }
}
