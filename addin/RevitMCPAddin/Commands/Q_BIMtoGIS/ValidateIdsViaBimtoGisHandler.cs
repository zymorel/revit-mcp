// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.Q_BIMtoGIS
{
    public class ValidateIdsViaBimtoGisHandler : ICommandHandler
    {
        public async Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            var idsPath     = parameters["ids_file_path"]?.ToString() ?? throw new ArgumentException("ids_file_path requis.");
            var bimtogisUrl = parameters["bimtogis_url"]?.ToString() ?? throw new ArgumentException("bimtogis_url requis.");

            if (!File.Exists(idsPath)) throw new Exception($"Fichier IDS introuvable: {idsPath}");

            using var client  = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
            using var content = new MultipartFormDataContent();
            var fileBytes     = File.ReadAllBytes(idsPath);
            var fileContent   = new ByteArrayContent(fileBytes);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/xml");
            content.Add(fileContent, "ids_file", Path.GetFileName(idsPath));

            var endpoint = $"{bimtogisUrl.TrimEnd('/')}/api/validate/ids";
            try
            {
                var response = await client.PostAsync(endpoint, content);
                var body     = await response.Content.ReadAsStringAsync();
                return new { status = response.IsSuccessStatusCode ? "ok" : "error", result = body };
            }
            catch (Exception ex)
            {
                return new { status = "error", error = ex.Message };
            }
        }
    }
}
