using System.Text.Json.Serialization;

namespace ObiletCase.Models
{
    public class BusLocationResponse
    {
        [JsonPropertyName("data")]
        public List<BusLocation>? Data { get; set; }
    }

    public class BusLocation
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }
}