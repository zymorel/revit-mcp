// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.O_Export
{
    public class ExportNwcHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var outputPath  = parameters["output_path"]?.ToString() ?? throw new ArgumentException("output_path requis.");
            var view3dId    = parameters["view_3d_id"]?.Value<long>();
            var exportScope = parameters["export_scope"]?.ToString() ?? "Model";

            var dir      = Path.GetDirectoryName(outputPath);
            var filename = Path.GetFileNameWithoutExtension(outputPath);
            Directory.CreateDirectory(dir);

            var opts = new NavisworksExportOptions
            {
                ExportScope = exportScope == "View"
                    ? NavisworksExportScope.View
                    : NavisworksExportScope.Model,
                Coordinates = NavisworksCoordinates.Shared,
            };

            if (view3dId.HasValue && exportScope == "View")
                opts.ViewId = new ElementId(view3dId.Value);

            doc.Export(dir, filename, opts);

            return Task.FromResult<object>(new { status = "ok", output_path = outputPath });
        }
    }
}
