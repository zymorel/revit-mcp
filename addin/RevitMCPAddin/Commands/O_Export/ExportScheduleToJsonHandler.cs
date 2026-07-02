// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.O_Export
{
    public class ExportScheduleToJsonHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var scheduleId = parameters["schedule_id"]?.Value<long>() ?? throw new ArgumentException("schedule_id requis.");
            var schedule   = doc.GetElement(new ElementId(scheduleId)) as ViewSchedule
                ?? throw new Exception($"ViewSchedule {scheduleId} introuvable.");

            // Export via CSV intermédiaire en mémoire
            var tempPath = Path.Combine(Path.GetTempPath(), $"revitmcp_{scheduleId}.csv");
            var opts = new ViewScheduleExportOptions
            {
                FieldDelimiter = ",",
                Title          = false,
                TextQualifier  = ExportTextQualifier.DoubleQuote,
            };
            schedule.Export(Path.GetTempPath(), Path.GetFileName(tempPath), opts);

            var rows = new List<Dictionary<string, string>>();
            var lines = File.ReadAllLines(tempPath);
            string[] headers = null;

            foreach (var line in lines)
            {
                var cols = line.Split(',').Select(c => c.Trim('"')).ToArray();
                if (headers == null) { headers = cols; continue; }
                var row = new Dictionary<string, string>();
                for (int i = 0; i < headers.Length && i < cols.Length; i++)
                    row[headers[i]] = cols[i];
                rows.Add(row);
            }

            File.Delete(tempPath);
            return Task.FromResult<object>(new { schedule_name = schedule.Name, row_count = rows.Count, rows });
        }
    }
}
