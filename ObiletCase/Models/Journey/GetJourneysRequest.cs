using System.Text.Json.Serialization;

namespace ObiletCase.Models
{
    public class GetJourneysRequest
    {
        [JsonPropertyName("device-session")]
        public DeviceSessionRequest DeviceSession { get; set; } = new();

        [JsonPropertyName("date")]
        public string Date { get; set; } = string.Empty;

        [JsonPropertyName("language")]
        public string Language { get; set; } = "tr-TR";

        [JsonPropertyName("data")]
        public JourneyRequestData Data { get; set; } = new();
    }

    public class JourneyRequestData
    {
        [JsonPropertyName("origin-id")]
        public int OriginId { get; set; }

        [JsonPropertyName("destination-id")]
        public int DestinationId { get; set; }

        [JsonPropertyName("departure-date")]
        public string DepartureDate { get; set; } = string.Empty;
    }
}