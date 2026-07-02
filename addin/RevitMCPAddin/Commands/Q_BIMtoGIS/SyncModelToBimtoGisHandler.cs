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
    public class SyncModelToBimtoGisHandler : ICommandHandler
    {
        public async Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var bimtogisUrl = parameters["bimtogis_url"]?.ToString() ?? throw new ArgumentException("bimtogis_url requis.");

            // 1. Récupérer les infos du modèle
            var modelHandler = new Commands.A_Model.GetModelInfoHandler();
            var modelInfo    = await modelHandler.ExecuteAsync(new JObject(), doc);

            // 2. Récupérer les éléments principaux
            var elemHandler = new Commands.B_Elements.GetElementsHandler();
            var wallsInfo   = await elemHandler.ExecuteAsync(JObject.FromObject(new { category = "Walls" }), doc);
            var floorsInfo  = await elemHandler.ExecuteAsync(JObject.FromObject(new { category = "Floors" }), doc);
            var roomsInfo   = await elemHandler.ExecuteAsync(JObject.FromObject(new { category = "Rooms" }), doc);

            var payload = JsonConvert.SerializeObject(new
            {
                source     = "revit-mcp",
                model_info = modelInfo,
                elements   = new { walls = wallsInfo, floors = floorsInfo, rooms = roomsInfo },
                synced_at  = DateTime.UtcNow.ToString("o")
            });

            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
            var content  = new StringContent(payload, Encoding.UTF8, "application/json");
            var endpoint = $"{bimtogisUrl.TrimEnd('/')}/api/sync/revit";

            try
            {
                var response = await client.PostAsync(endpoint, content);
                return new { status = response.IsSuccessStatusCode ? "ok" : "error", http_status = (int)response.StatusCode, endpoint };
            }
            catch (Exception ex)
            {
                return new { status = "error", error = ex.Message };
            }
        }
    }
}
