// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.Q_BIMtoGIS
{
    public class PushElementsToSupabaseHandler : ICommandHandler
    {
        public async Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var supabaseUrl = parameters["supabase_url"]?.ToString() ?? throw new ArgumentException("supabase_url requis.");
            var supabaseKey = parameters["supabase_key"]?.ToString() ?? throw new ArgumentException("supabase_key requis.");
            var category    = parameters["category"]?.ToString() ?? "Walls";

            // 1. Exporter le GeoJSON
            var geoJsonHandler = new Commands.C_GeoJson.ExportGeoJsonHandler();
            var geoResult = await geoJsonHandler.ExecuteAsync(
                JObject.FromObject(new { category, level = parameters["level"]?.ToString() }), doc
            ) as dynamic;

            var geojsonStr = geoResult?.geojson as string ?? "{}";
            var featureCount = geoResult?.feature_count ?? 0;

            // 2. Poster vers Supabase REST API
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("apikey", supabaseKey);
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {supabaseKey}");
            client.DefaultRequestHeaders.Add("Prefer", "return=minimal");

            var payload = JsonConvert.SerializeObject(new
            {
                model_title = doc.Title,
                category,
                geojson     = geojsonStr,
                created_at  = DateTime.UtcNow.ToString("o")
            });

            var content  = new StringContent(payload, Encoding.UTF8, "application/json");
            var endpoint = $"{supabaseUrl.TrimEnd('/')}/rest/v1/ifc_elements";
            var response = await client.PostAsync(endpoint, content);

            return new
            {
                status        = response.IsSuccessStatusCode ? "ok" : "error",
                http_status   = (int)response.StatusCode,
                feature_count = featureCount,
                endpoint
            };
        }
    }
}
