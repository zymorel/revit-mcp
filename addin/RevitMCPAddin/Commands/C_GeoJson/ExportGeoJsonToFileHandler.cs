// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.C_GeoJson
{
    public class ExportGeoJsonToFileHandler : ICommandHandler
    {
        public async Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            var outputPath = parameters["output_path"]?.ToString()
                ?? throw new ArgumentException("output_path requis.");

            var handler = new ExportGeoJsonHandler();
            var result  = await handler.ExecuteAsync(parameters, doc) as dynamic;

            var geojsonStr = result.geojson as string;
            File.WriteAllText(outputPath, geojsonStr, System.Text.Encoding.UTF8);

            return new { status = "ok", output_path = outputPath, feature_count = result.feature_count };
        }
    }
}
