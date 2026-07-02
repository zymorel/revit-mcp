// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.O_Export
{
    public class ExportScheduleToCsvHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var scheduleId = parameters["schedule_id"]?.Value<long>() ?? throw new ArgumentException("schedule_id requis.");
            var outputPath = parameters["output_path"]?.ToString() ?? throw new ArgumentException("output_path requis.");

            var schedule = doc.GetElement(new ElementId(scheduleId)) as ViewSchedule
                ?? throw new Exception($"ViewSchedule {scheduleId} introuvable.");

            var dir      = Path.GetDirectoryName(outputPath);
            var filename = Path.GetFileName(outputPath);
            Directory.CreateDirectory(dir);

            var opts = new ViewScheduleExportOptions
            {
                FieldDelimiter = ",",
                Title          = true,
                TextQualifier  = ExportTextQualifier.DoubleQuote,
            };

            schedule.Export(dir, filename, opts);

            return Task.FromResult<object>(new { status = "ok", output_path = outputPath });
        }
    }
}
