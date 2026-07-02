// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.I_Views
{
    public class CreateFloorPlanViewHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            string levelName = parameters["level_name"]?.ToString() ?? throw new ArgumentException("level_name requis.");
            string viewName = parameters["view_name"]?.ToString() ?? throw new ArgumentException("view_name requis.");

            var level = new FilteredElementCollector(doc)
                .OfClass(typeof(Level))
                .Cast<Level>()
                .FirstOrDefault(l => l.Name.Equals(levelName, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception($"Level '{levelName}' introuvable.");

            var viewFamilyType = new FilteredElementCollector(doc)
                .OfClass(typeof(ViewFamilyType))
                .Cast<ViewFamilyType>()
                .FirstOrDefault(vft => vft.ViewFamily == ViewFamily.FloorPlan)
                ?? throw new Exception("Aucun ViewFamilyType de type FloorPlan disponible.");

            using var tx = new Transaction(doc, "MCP: CreateFloorPlanView");
            tx.Start();

            var view = ViewPlan.Create(doc, viewFamilyType.Id, level.Id);
            view.Name = viewName;

            tx.Commit();

            return Task.FromResult<object>(new
            {
                status = "ok",
                view_id = view.Id.Value,
                view_name = view.Name,
                level = level.Name
            });
        }
    }
}
