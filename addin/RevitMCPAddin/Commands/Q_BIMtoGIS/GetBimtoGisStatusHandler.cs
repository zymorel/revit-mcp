// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.Q_BIMtoGIS
{
    public class GetBimtoGisStatusHandler : ICommandHandler
    {
        public async Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            var bimtogisUrl = parameters["bimtogis_url"]?.ToString() ?? throw new ArgumentException("bimtogis_url requis.");

            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            try
            {
                var response = await client.GetAsync($"{bimtogisUrl.TrimEnd('/')}/health");
                var body     = await response.Content.ReadAsStringAsync();
                return new { status = response.IsSuccessStatusCode ? "ok" : "error", http_status = (int)response.StatusCode, body };
            }
            catch (Exception ex)
            {
                return new { status = "unreachable", error = ex.Message };
            }
        }
    }
}
