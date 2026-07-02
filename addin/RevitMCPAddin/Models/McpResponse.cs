// Auteur : Morel Zeulieu
using Newtonsoft.Json;

namespace RevitMCPAddin.Models
{
    public class McpResponse
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("result")]
        public object Result { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        public static McpResponse Ok(string id, object result) =>
            new McpResponse { Id = id, Status = "ok", Result = result };

        public static McpResponse Error(string id, string message) =>
            new McpResponse { Id = id, Status = "error", Message = message };
    }
}
