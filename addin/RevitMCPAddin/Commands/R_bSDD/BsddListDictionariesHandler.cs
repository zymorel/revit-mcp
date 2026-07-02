// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.R_bSDD
{
    public class BsddListDictionariesHandler : ICommandHandler
    {
        private const string BASE_URL = "https://api.bsdd.buildingsmart.org";

        public async Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("User-Agent", "revit-mcp/1.0");

            var response = await client.GetAsync($"{BASE_URL}/api/Dictionary/v1");
            var body     = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return new { status = "error", http_status = (int)response.StatusCode };

            var parsed = JsonConvert.DeserializeObject(body);
            return new { status = "ok", dictionaries = parsed };
        }
    }
}
