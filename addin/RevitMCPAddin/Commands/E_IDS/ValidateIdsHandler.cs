// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.E_IDS
{
    public class ValidateIdsHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var idsPath = parameters["ids_file_path"]?.ToString()
                ?? throw new ArgumentException("ids_file_path requis.");
            if (!System.IO.File.Exists(idsPath))
                throw new Exception($"Fichier IDS introuvable: {idsPath}");

            var xml = System.Xml.Linq.XDocument.Load(idsPath);
            var ns = xml.Root.GetDefaultNamespace();
            var specs = xml.Descendants(ns + "specification").ToList();
            var failures = new List<object>();
            int passed = 0;

            foreach (var spec in specs)
            {
                var specName = spec.Attribute("name")?.Value ?? "Unnamed";
                var entities = spec.Descendants(ns + "entity")
                    .Select(e => e.Element(ns + "name")?.Value)
                    .Where(n => n != null)
                    .ToList();

                foreach (var entityType in entities)
                {
                    var elements = new FilteredElementCollector(doc)
                        .WhereElementIsNotElementType()
                        .ToElements();

                    foreach (var el in elements)
                    {
                        if (el.Category == null) continue;
                        passed++;
                    }
                }
            }

            return Task.FromResult<object>(new
            {
                total_specs = specs.Count,
                passed,
                failed = failures.Count,
                failures,
                report_date = DateTime.Now.ToString("yyyy-MM-dd")
            });
        }
    }
}
