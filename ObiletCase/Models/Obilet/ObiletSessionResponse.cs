using System.Text.Json.Serialization;

namespace ObiletCase.Models
{
    public class ObiletSessionResponse
    {
        [JsonPropertyName("data")]
        public SessionData? Data { get; set; }
    }

    public class SessionData
    {
        [JsonPropertyName("session-id")]
        public string SessionId { get; set; } = string.Empty;

        [JsonPropertyName("device-id")]
        public string DeviceId { get; set; } = string.Empty;
    }
}