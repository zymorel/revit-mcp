// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.I_Views
{
    public class ExportViewToImageHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var viewId     = parameters["view_id"]?.Value<long>() ?? throw new ArgumentException("view_id requis.");
            var outputPath = parameters["output_path"]?.ToString() ?? throw new ArgumentException("output_path requis.");
            var dpi        = parameters["dpi"]?.Value<int>() ?? 150;

            var opts = new ImageExportOptions
            {
                ExportRange       = ExportRange.SetOfViews,
                FilePath          = outputPath,
                FitDirection      = FitDirectionType.Horizontal,
                HLRandWFViewsFileType = ImageFileType.PNG,
                ImageResolution   = ImageResolution.DPI_150,
                PixelSize         = 1920,
                ZoomType          = ZoomFitType.FitToPage,
            };
            opts.SetViewsAndSheets(new System.Collections.Generic.List<ElementId> { new ElementId(viewId) });

            doc.ExportImage(opts);

            return Task.FromResult<object>(new { status = "ok", output_path = outputPath });
        }
    }
}
