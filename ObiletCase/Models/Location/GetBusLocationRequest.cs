using System.Text.Json.Serialization;

namespace ObiletCase.Models
{
    public class GetBusLocationsRequest
    {
        [JsonPropertyName("data")]
        public string? Data { get; set; } = null;

        [JsonPropertyName("device-session")]
        public DeviceSessionRequest DeviceSession { get; set; } = new();

        [JsonPropertyName("date")]
        public string Date { get; set; } = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss");

        [JsonPropertyName("language")]
        public string Language { get; set; } = "tr-TR";
    }

    public class DeviceSessionRequest
    {
        [JsonPropertyName("session-id")]
        public string SessionId { get; set; } = string.Empty;

        [JsonPropertyName("device-id")]
        public string DeviceId { get; set; } = string.Empty;
    }
}