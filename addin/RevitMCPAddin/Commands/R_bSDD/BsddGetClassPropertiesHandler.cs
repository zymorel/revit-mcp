// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.R_bSDD
{
    public class BsddGetClassPropertiesHandler : ICommandHandler
    {
        private const string BASE_URL = "https://api.bsdd.buildingsmart.org";

        public async Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            var classUri = parameters["class_uri"]?.ToString() ?? throw new ArgumentException("class_uri requis.");

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("User-Agent", "revit-mcp/1.0");

            var url      = $"{BASE_URL}/api/Class/v1?Uri={Uri.EscapeDataString(classUri)}&IncludeClassProperties=true";
            var response = await client.GetAsync(url);
            var body     = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return new { status = "error", http_status = (int)response.StatusCode };

            var parsed = JsonConvert.DeserializeObject(body);
            return new { status = "ok", class_uri = classUri, data = parsed };
        }
    }
}
