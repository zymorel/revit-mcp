// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.A_Model
{
    public class SetProjectInfoHandler : ICommandHandler
    {
        public Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var field = parameters["field"]?.ToString()
                ?? throw new ArgumentException("Paramètre 'field' requis.");
            var value = parameters["value"]?.ToString() ?? "";

            using var tx = new Transaction(doc, "MCP: Set Project Info");
            tx.Start();

            var pi = doc.ProjectInformation;
            switch (field.ToLower())
            {
                case "projectname":   pi.Name         = value; break;
                case "number":        pi.Number       = value; break;
                case "address":       pi.Address      = value; break;
                case "author":        pi.Author       = value; break;
                case "buildingname":  pi.BuildingName = value; break;
                case "clientname":    pi.ClientName   = value; break;
                case "status":        pi.Status       = value; break;
                case "issuedate":     pi.IssueDate    = value; break;
                default: throw new ArgumentException($"Champ '{field}' non supporté.");
            }

            tx.Commit();
            return Task.FromResult<object>(new { status = "ok", field, value });
        }
    }
}
