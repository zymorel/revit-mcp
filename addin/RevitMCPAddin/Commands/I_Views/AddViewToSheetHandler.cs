// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.I_Views
{
    public class AddViewToSheetHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var viewId  = parameters["view_id"]?.Value<long>() ?? throw new ArgumentException("view_id requis.");
            var sheetId = parameters["sheet_id"]?.Value<long>() ?? throw new ArgumentException("sheet_id requis.");
            var pos     = parameters["position"];
            var u = (pos?["u"]?.Value<double>() ?? 0.5) / 0.3048;
            var v = (pos?["v"]?.Value<double>() ?? 0.5) / 0.3048;

            using var tx = new Transaction(doc, "MCP: Add View to Sheet");
            tx.Start();
            var vp = Viewport.Create(doc, new ElementId(sheetId), new ElementId(viewId), new XYZ(u, v, 0));
            tx.Commit();

            return Task.FromResult<object>(new { status = "ok", viewport_id = vp.Id.Value });
        }
    }
}
