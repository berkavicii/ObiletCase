using System.Text.Json.Serialization;

namespace ObiletCase.Models
{
    public class GetSessionRequest
    {
        [JsonPropertyName("type")]
        public int Type { get; set; } = 7;

        [JsonPropertyName("connection")]
        public ConnectionInfo Connection { get; set; } = new();

        [JsonPropertyName("browser")]
        public BrowserInfo Browser { get; set; } = new();
    }

    public class ConnectionInfo
    {
        [JsonPropertyName("ip-address")]
        public string IpAddress { get; set; } = "127.0.0.1";

        [JsonPropertyName("port")]
        public string Port { get; set; } = "5117";
    }

    public class BrowserInfo
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "Chrome";

        [JsonPropertyName("version")]
        public string Version { get; set; } = "120.0.0.0";
    }
}