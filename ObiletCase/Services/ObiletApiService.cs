using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using ObiletCase.Models;

namespace ObiletCase.Services
{
    public class ObiletApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ObiletApiSettings _settings;

        public ObiletApiService(HttpClient httpClient, IOptions<ObiletApiSettings> options)
        {
            _httpClient = httpClient;
            _settings = options.Value;
        }

        public async Task<DeviceSession?> GetSessionAsync()
        {
            var requestModel = new GetSessionRequest();

            var json = JsonSerializer.Serialize(requestModel);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Basic {_settings.Token}");

            var response = await _httpClient.PostAsync($"{_settings.BaseUrl}/client/getsession", content);
            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"StatusCode: {(int)response.StatusCode}, Response: {responseText}");
            }

            var result = JsonSerializer.Deserialize<ObiletSessionResponse>(responseText, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return new DeviceSession
            {
                SessionId = result.Data.SessionId,
                DeviceId = result.Data.DeviceId
            };
        }

        public async Task<List<BusLocation>> GetBusLocationsAsync(DeviceSession session)
        {
            var requestModel = new GetBusLocationsRequest
            {
                DeviceSession = new DeviceSessionRequest
                {
                    SessionId = session.SessionId,
                    DeviceId = session.DeviceId
                },
                Language = "tr-TR"
            };

            var json = JsonSerializer.Serialize(requestModel);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Basic {_settings.Token}");

            var response = await _httpClient.PostAsync($"{_settings.BaseUrl}/location/getbuslocations", content);
            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Location request failed. StatusCode: {(int)response.StatusCode}, Response: {responseText}");
            }

            var result = JsonSerializer.Deserialize<BusLocationResponse>(responseText, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return result?.Data ?? new List<BusLocation>();
        }

        public async Task<List<JourneyItem>> GetJourneysAsync(DeviceSession session, int originId, int destinationId, DateTime departureDate)
        {
            var requestModel = new GetJourneysRequest
            {
                DeviceSession = new DeviceSessionRequest
                {
                    SessionId = session.SessionId,
                    DeviceId = session.DeviceId
                },
                Language = "tr-TR",
                Date = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss"),
                Data = new JourneyRequestData
                {
                    OriginId = originId,
                    DestinationId = destinationId,
                    DepartureDate = departureDate.ToString("yyyy-MM-dd")
                }
            };

            var json = JsonSerializer.Serialize(requestModel);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Basic {_settings.Token}");

            var response = await _httpClient.PostAsync($"{_settings.BaseUrl}/journey/getbusjourneys", content);
            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Journey isteği hatalı. StatusCode: {(int)response.StatusCode}, Response: {responseText}");
            }

            var result = JsonSerializer.Deserialize<JourneyResponse>(responseText, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            var journeys = result?.Data ?? new List<JourneyItem>();

            return journeys
                .Where(x => x.Journey != null)
                .OrderBy(x => DateTime.TryParse(x.Journey!.Departure, out var dt) ? dt : DateTime.MaxValue)
                .ToList();
        }
    }
}