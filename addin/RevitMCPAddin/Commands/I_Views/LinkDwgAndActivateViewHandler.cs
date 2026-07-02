// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.I_Views
{
    public class LinkDwgAndActivateViewHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var dwgPath = parameters["dwg_path"]?.ToString() ?? throw new ArgumentException("dwg_path requis.");
            var viewId  = parameters["view_id"]?.Value<long>() ?? throw new ArgumentException("view_id requis.");
            var origin  = parameters["origin"];
            var ox = (origin?["x"]?.Value<double>() ?? 0) / 0.3048;
            var oy = (origin?["y"]?.Value<double>() ?? 0) / 0.3048;

            var view = doc.GetElement(new ElementId(viewId)) as View ?? throw new Exception("Vue introuvable.");

            var opts = new DWGImportOptions
            {
                Placement = ImportPlacement.Origin,
                Unit      = ImportUnit.Meter,
            };

            using var tx = new Transaction(doc, "MCP: Link DWG");
            tx.Start();
            doc.Import(dwgPath, opts, view, out ElementId importId);
            tx.Commit();

            return Task.FromResult<object>(new { status = "ok", import_id = importId.Value, view_id = viewId });
        }
    }
}
