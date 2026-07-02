// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.A_Model
{
    public class GetLinkedFilesHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var links = new FilteredElementCollector(doc)
                .OfClass(typeof(RevitLinkInstance))
                .Cast<RevitLinkInstance>()
                .Select(l =>
                {
                    var type = doc.GetElement(l.GetTypeId()) as RevitLinkType;
                    return new
                    {
                        name           = l.Name,
                        type           = "RVT",
                        path           = type != null ? ModelPathUtils.ConvertModelPathToUserVisiblePath(type.GetExternalFileReference().GetPath()) : "",
                        status         = type?.GetLinkedFileStatus().ToString() ?? "Unknown",
                        instance_count = 1
                    };
                }).ToList<object>();

            var imports = new FilteredElementCollector(doc)
                .OfClass(typeof(ImportInstance))
                .Cast<ImportInstance>()
                .Select(i => new
                {
                    name           = i.Name,
                    type           = i.IsLinked ? "DWG/Linked" : "DWG/Import",
                    path           = "",
                    status         = "Loaded",
                    instance_count = 1
                }).ToList<object>();

            return Task.FromResult<object>(new { linked_rvt = links, imported_dwg = imports });
        }
    }
}
