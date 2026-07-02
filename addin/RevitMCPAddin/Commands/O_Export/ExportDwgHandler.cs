// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.O_Export
{
    public class ExportDwgHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var viewId     = parameters["view_id"]?.Value<long>() ?? throw new ArgumentException("view_id requis.");
            var outputPath = parameters["output_path"]?.ToString() ?? throw new ArgumentException("output_path requis.");
            var dir        = Path.GetDirectoryName(outputPath);
            var filename   = Path.GetFileNameWithoutExtension(outputPath);
            Directory.CreateDirectory(dir);

            var opts = new DWGExportOptions
            {
                FileVersion = ACADVersion.R2018,
                MergedViews = true,
            };

            doc.Export(dir, filename, new List<ElementId> { new ElementId(viewId) }, opts);

            return Task.FromResult<object>(new { status = "ok", output_path = outputPath });
        }
    }
}
