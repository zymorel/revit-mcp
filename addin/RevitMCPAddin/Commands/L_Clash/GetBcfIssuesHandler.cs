// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace RevitMCPAddin.Commands.L_Clash
{
    public class GetBcfIssuesHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            var bcfPath = parameters["bcf_file_path"]?.ToString() ?? throw new ArgumentException("bcf_file_path requis.");
            if (!File.Exists(bcfPath)) throw new Exception($"Fichier BCF introuvable: {bcfPath}");

            var issues = new List<object>();

            using var zip = ZipFile.OpenRead(bcfPath);
            var markupEntries = zip.Entries.Where(e => e.Name == "markup.bcf").ToList();

            foreach (var entry in markupEntries)
            {
                using var stream = entry.Open();
                var xdoc = XDocument.Load(stream);
                var ns   = xdoc.Root?.GetDefaultNamespace() ?? XNamespace.None;

                var topic = xdoc.Descendants(ns + "Topic").FirstOrDefault();
                if (topic == null) continue;

                issues.Add(new
                {
                    id          = topic.Attribute("Guid")?.Value,
                    title       = topic.Element(ns + "Title")?.Value,
                    status      = topic.Element(ns + "TopicStatus")?.Value ?? "Open",
                    type        = topic.Element(ns + "TopicType")?.Value,
                    description = topic.Element(ns + "Description")?.Value,
                    priority    = topic.Element(ns + "Priority")?.Value,
                    author      = topic.Element(ns + "CreationAuthor")?.Value,
                    created     = topic.Element(ns + "CreationDate")?.Value,
                });
            }

            return Task.FromResult<object>(new { count = issues.Count, issues });
        }
    }
}
