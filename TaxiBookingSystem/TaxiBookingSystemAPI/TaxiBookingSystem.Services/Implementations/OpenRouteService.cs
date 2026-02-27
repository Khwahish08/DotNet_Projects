using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace TaxiBookingSystem.Services.Implementations
{
    public class OpenRouteService : IRouteService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly ILogger<OpenRouteService> _logger;

        public OpenRouteService(HttpClient httpClient, IConfiguration config, ILogger<OpenRouteService> logger)
        {
            _httpClient = httpClient;
            _config = config;
            _logger = logger;
        }

        public async Task<double> GetDistanceAsync(double pickupLat, double pickupLng, double dropLat, double dropLng)
        {
            var apiKey = _config["OpenRoute:ApiKey"]?.Trim();
            if (string.IsNullOrEmpty(apiKey))
            {
                _logger.LogError("OpenRouteService API key is missing.");
                throw new InvalidOperationException("OpenRouteService API key is missing.");
            }

            var url = $"https://api.openrouteservice.org/v2/directions/driving-car" +
                      $"?api_key={Uri.EscapeDataString(apiKey)}" +
                      $"&start={pickupLng},{pickupLat}" +
                      $"&end={dropLng},{dropLat}";

            _logger.LogInformation("Sending request to OpenRouteService for coordinates: ({PickupLat},{PickupLng}) -> ({DropLat},{DropLng})", pickupLat, pickupLng, dropLat, dropLng);

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                _logger.LogError("OpenRouteService request failed: {StatusCode} {Reason}\n{Content}", response.StatusCode, response.ReasonPhrase, content);
                throw new HttpRequestException($"OpenRouteService request failed: {(int)response.StatusCode} {response.ReasonPhrase}\n{content}");
            }

            var json = await response.Content.ReadAsStringAsync();
            dynamic data = JsonConvert.DeserializeObject(json);

            double meters = data.features[0].properties.segments[0].distance;
            double km = meters / 1000.0;

            _logger.LogInformation("Distance calculated from OpenRouteService: {DistanceKm} km", km);
            return km;
        }
    }
}