// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.O_Export
{
    public class ExportPdfHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var sheetIds   = parameters["sheet_ids"]?.ToObject<List<long>>() ?? throw new ArgumentException("sheet_ids requis.");
            var outputPath = parameters["output_path"]?.ToString() ?? throw new ArgumentException("output_path requis.");

            var opts = new PDFExportOptions
            {
                FileName          = Path.GetFileNameWithoutExtension(outputPath),
                Combine           = true,
                StopOnError       = false,
                PaperFormat       = ExportPaperFormat.Default,
                ZoomType          = ZoomType.Zoom,
                ZoomPercentage    = 100,
            };

            var viewIds = sheetIds.Select(id => new ElementId(id)).ToList();
            doc.Export(Path.GetDirectoryName(outputPath), viewIds, opts);

            return Task.FromResult<object>(new { status = "ok", output_path = outputPath, sheet_count = sheetIds.Count });
        }
    }
}
