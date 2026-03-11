using System.Text.Json.Serialization;

namespace ObiletCase.Models
{
    public class JourneyResponse
    {
        [JsonPropertyName("data")]
        public List<JourneyItem>? Data { get; set; }
    }

    public class JourneyItem
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("partner-name")]
        public string PartnerName { get; set; } = string.Empty;

        [JsonPropertyName("origin-location")]
        public string OriginLocation { get; set; } = string.Empty;

        [JsonPropertyName("destination-location")]
        public string DestinationLocation { get; set; } = string.Empty;

        [JsonPropertyName("journey")]
        public JourneyDetail? Journey { get; set; }
    }

    public class JourneyDetail
    {
        [JsonPropertyName("departure")]
        public string Departure { get; set; } = string.Empty;

        [JsonPropertyName("arrival")]
        public string Arrival { get; set; } = string.Empty;

        [JsonPropertyName("internet-price")]
        public decimal InternetPrice { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; } = string.Empty;
    }
}