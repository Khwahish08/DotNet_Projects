using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.NetworkInformation;
using System.Reflection;
using TaxiBookingSystemWeb.Models.ApiModels.Driver;
using TaxiBookingSystemWeb.Models.ApiModels.Ride;
using TaxiBookingSystemWeb.Models.ApiModels.Vehicle;
using TaxiBookingSystemWeb.Models.ViewModels.Driver;
using TaxiBookingSystemWeb.Models.ViewModels.Ride;
using TaxiBookingSystemWeb.Services.Interfaces;


namespace TaxiBookingSystemWeb.Services.Implementations
{
    public class DriverService : IDriverService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private readonly IGeocodingService _geocodingService;

        public DriverService(HttpClient httpClient, IConfiguration config, IGeocodingService geocodingService)
        {
            _httpClient = httpClient;
            _baseUrl = config["ApiSettings:BaseUrl"]!;
            _geocodingService = geocodingService;
        }

        private void SetToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        private async Task EnsureSuccessAsync(HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }
        }

        public async Task<DriverProfileApiModel?> GetProfileAsync(string token)
        {
            SetToken(token);

            var response = await _httpClient.GetAsync($"{_baseUrl}/driver/profile");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            await EnsureSuccessAsync(response);

            return await response.Content.ReadFromJsonAsync<DriverProfileApiModel>();
        }

        public async Task RegisterVehicleAsync(string token, RegisterVehicleViewModel model)
        {
            SetToken(token);

            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/driver/register", model);

            await EnsureSuccessAsync(response);
        }

        public async Task GoOnlineAsync(string token, UpdateLocationViewModel model)
        {
            SetToken(token);

            var (currentLatitude, currentLongitude) =
               await _geocodingService.GetCoordinatesAsync(model.CurrentLocation);

            var request = new GoOnlineApiModel
            {
                Latitude = currentLatitude,
                Longitude = currentLongitude
            };

            var response = await _httpClient.PutAsJsonAsync(
                $"{_baseUrl}/driver/go-online",
                request);

            await EnsureSuccessAsync(response);
        }

        public async Task GoOfflineAsync(string token)
        {
            SetToken(token);

            var response = await _httpClient.PutAsync($"{_baseUrl}/driver/go-offline", null);

            await EnsureSuccessAsync(response);
        }

        public async Task UpdateLocationAsync(string token, UpdateLocationViewModel model)
        {
            SetToken(token);

            var (currentLatitude, currentLongitude) =
                await _geocodingService.GetCoordinatesAsync(model.CurrentLocation);

            var request = new UpdateLoactionApiModel
            {
                Latitude = currentLatitude,
                Longitude = currentLongitude,
            };

            var response = await _httpClient.PutAsJsonAsync(
                $"{_baseUrl}/driver/update-location",
                request);

            await EnsureSuccessAsync(response);
        }

        public async Task<List<RideDetailsApiModel>> GetDriverRidesAsync(string token)
        {
            SetToken(token);

            var response = await _httpClient.GetAsync($"{_baseUrl}/ride/driver-rides");

            await EnsureSuccessAsync(response);

            return await response.Content
                .ReadFromJsonAsync<List<RideDetailsApiModel>>()
                ?? new List<RideDetailsApiModel>();
        }

        public async Task AcceptRideAsync(string token, Guid rideRequestId)
        {
            SetToken(token);

            var response = await _httpClient
                .PostAsync($"{_baseUrl}/riderequest/accept/{rideRequestId}", null);

            await EnsureSuccessAsync(response);
        }

        public async Task RejectRideAsync(string token, Guid rideRequestId)
        {
            SetToken(token);

            var response = await _httpClient
                .PostAsync($"{_baseUrl}/riderequest/reject/{rideRequestId}", null);

            await EnsureSuccessAsync(response);
        }

        public async Task StartRideAsync(string token, Guid rideId, string pin)
        {
            SetToken(token);

            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/ride/start", new { RideId = rideId, Pin = pin });

            await EnsureSuccessAsync(response);
        }

        public async Task CompleteRideAsync(string token, Guid rideId)
        {
            SetToken(token);

            var response = await _httpClient.PostAsync(
                $"{_baseUrl}/ride/{rideId}/complete",
                null);

            await EnsureSuccessAsync(response);
        }

        public async Task<RideDetailsApiModel?> GetRideDetailsAsync(string token, Guid rideId)
        {
            SetToken(token);

            var response = await _httpClient.GetAsync($"{_baseUrl}/ride/{rideId}");

            await EnsureSuccessAsync(response);

            return await response.Content.ReadFromJsonAsync<RideDetailsApiModel>();
        }

        public async Task CancelRideAsync(string token, CancelRideViewModel model)
        {
            SetToken(token);

            var request = new CancelRideApiModel
            {
                RideId = model.RideId,
                CancellationReasonId = model.CancellationReasonId
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"{_baseUrl}/ride/cancel",
                request);

            await EnsureSuccessAsync(response);
        }

        public async Task<List<VehicleTypeApiModel>> GetVehicleTypesAsync(string token)
        {
            SetToken(token);

            var response = await _httpClient.GetAsync($"{_baseUrl}/ride/vehicle-types");

            await EnsureSuccessAsync(response);

            return await response.Content
                .ReadFromJsonAsync<List<VehicleTypeApiModel>>()
                ?? new List<VehicleTypeApiModel>();
        }
    }
}