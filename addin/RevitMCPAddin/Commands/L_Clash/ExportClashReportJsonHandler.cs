// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.L_Clash
{
    public class ExportClashReportJsonHandler : ICommandHandler
    {
        public async Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var outputPath = parameters["output_path"]?.ToString() ?? throw new ArgumentException("output_path requis.");

            var handler = new RunInterferenceCheckAllDisciplinesHandler();
            var report  = await handler.ExecuteAsync(new JObject(), doc);

            var json = JsonConvert.SerializeObject(new
            {
                report_date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                model       = doc.Title,
                results     = report
            }, Formatting.Indented);

            File.WriteAllText(outputPath, json, System.Text.Encoding.UTF8);
            return new { status = "ok", output_path = outputPath };
        }
    }
}
