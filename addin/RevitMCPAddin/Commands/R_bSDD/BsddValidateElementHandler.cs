// Auteur : Morel Zeulieu
using Autodesk.Revit.DB;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace RevitMCPAddin.Commands.R_bSDD
{
    public class BsddValidateElementHandler : ICommandHandler
    {
        private const string BASE_URL = "https://api.bsdd.buildingsmart.org";

        public async Task<object> ExecuteAsync(JObject parameters, Document doc)
        {
            if (doc == null) throw new InvalidOperationException("Aucun document Revit ouvert.");

            var idVal    = parameters["element_id"]?.Value<long>() ?? throw new ArgumentException("element_id requis.");
            var classUri = parameters["class_uri"]?.ToString() ?? throw new ArgumentException("class_uri requis.");

            var el = doc.GetElement(new ElementId(idVal)) ?? throw new Exception($"Élément {idVal} introuvable.");

            // 1. Récupérer les propriétés requises de la classe bSDD
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("User-Agent", "revit-mcp/1.0");

            var url      = $"{BASE_URL}/api/Class/v1?Uri={Uri.EscapeDataString(classUri)}&IncludeClassProperties=true";
            var response = await client.GetAsync(url);
            var body     = await response.Content.ReadAsStringAsync();
            var classData = JsonConvert.DeserializeObject<JObject>(body);

            var requiredProps = classData?["classProperties"]?.ToObject<JArray>()
                ?.Where(p => p["isRequired"]?.Value<bool>() == true)
                .Select(p => p["name"]?.ToString())
                .Where(n => n != null)
                .ToList() ?? new List<string>();

            // 2. Vérifier que l'élément possède ces propriétés
            var missing = new List<string>();
            var present = new List<string>();

            foreach (var propName in requiredProps)
            {
                var param = el.LookupParameter(propName);
                if (param == null || string.IsNullOrEmpty(param.AsValueString() ?? param.AsString()))
                    missing.Add(propName);
                else
                    present.Add(propName);
            }

            return new
            {
                element_id       = idVal,
                class_uri        = classUri,
                required_count   = requiredProps.Count,
                present_count    = present.Count,
                missing_count    = missing.Count,
                is_compliant     = missing.Count == 0,
                present_properties = present,
                missing_properties = missing
            };
        }
    }
}
