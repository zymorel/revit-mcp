// Auteur : Morel Zeulieu
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace RevitMCPAddin.Models
{
    public class McpRequest
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("command")]
        public string Command { get; set; }

        [JsonProperty("params")]
        public JObject Params { get; set; }
    }
}
