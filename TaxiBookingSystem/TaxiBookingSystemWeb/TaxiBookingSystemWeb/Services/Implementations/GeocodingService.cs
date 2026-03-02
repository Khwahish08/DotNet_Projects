using System.Text.Json;
using TaxiBookingSystemWeb.Services.Interfaces;

namespace TaxiBookingSystemWeb.Services.Implementations
{
    public class GeocodingService : IGeocodingService
    {
        private readonly HttpClient _httpClient;

        public GeocodingService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(decimal lat, decimal lng)> GetCoordinatesAsync(string address)
        {
            var url =
                $"https://nominatim.openstreetmap.org/search?q={Uri.EscapeDataString(address)}&format=json&limit=1";

            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("TaxiBookingSystem");

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                throw new Exception("Unable to fetch coordinates.");

            var content = await response.Content.ReadAsStringAsync();

            var results = JsonSerializer.Deserialize<List<NominatimResponse>>(content);

            if (results == null || !results.Any())
                throw new Exception("Invalid address.");

            return (
                decimal.Parse(results[0].lat),
                decimal.Parse(results[0].lon)
            );
        }

        private class NominatimResponse
        {
            public string lat { get; set; }
            public string lon { get; set; }
        }
    }
}
