// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.R_bSDD
{
    public class BsddSearchClassHandler : ICommandHandler
    {
        private const string BASE_URL = "https://api.bsdd.buildingsmart.org";

        public async Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            var query     = parameters["query"]?.ToString() ?? throw new ArgumentException("query requis.");
            var dictUri   = parameters["dictionary_uri"]?.ToString();

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("User-Agent", "revit-mcp/1.0");

            var url = $"{BASE_URL}/api/SearchInDictionary/v1?SearchText={Uri.EscapeDataString(query)}";
            if (!string.IsNullOrEmpty(dictUri))
                url += $"&DictionaryUri={Uri.EscapeDataString(dictUri)}";

            var response = await client.GetAsync(url);
            var body     = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return new { status = "error", http_status = (int)response.StatusCode, body };

            var parsed = JsonConvert.DeserializeObject(body);
            return new { status = "ok", query, results = parsed };
        }
    }
}
