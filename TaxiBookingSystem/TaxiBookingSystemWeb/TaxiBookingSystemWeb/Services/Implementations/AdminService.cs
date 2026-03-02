using System.Net.Http.Headers;
using System.Net.Http.Json;
using TaxiBookingSystemWeb.Services.Interfaces;
using TaxiBookingSystemWeb.Models.ApiModels.Driver;
using TaxiBookingSystemWeb.Models.ApiModels.Ride;

namespace TaxiBookingSystemWeb.Services.Implementations
{
    public class AdminService : IAdminService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public AdminService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _baseUrl = config["ApiSettings:BaseUrl"]!;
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

        public async Task<List<RideDetailsApiModel>> GetAllRidesAsync(string token)
        {
            SetToken(token);

            var response = await _httpClient.GetAsync($"{_baseUrl}/ride/all");

            await EnsureSuccessAsync(response);

            return await response.Content.ReadFromJsonAsync<List<RideDetailsApiModel>>()
                   ?? new List<RideDetailsApiModel>();
        }

        public async Task<List<DriverDetailsApiModel>> GetPendingDriversAsync(string token)
        {
            SetToken(token);

            var response = await _httpClient.GetAsync($"{_baseUrl}/admin/pending-drivers");

            await EnsureSuccessAsync(response);

            return await response.Content.ReadFromJsonAsync<List<DriverDetailsApiModel>>()
                   ?? new List<DriverDetailsApiModel>();
        }

        public async Task<List<DriverDetailsApiModel>> GetApprovedDriversAsync(string token)
        {
            SetToken(token);

            var response = await _httpClient.GetAsync($"{_baseUrl}/admin/approved-drivers");

            await EnsureSuccessAsync(response);

            return await response.Content.ReadFromJsonAsync<List<DriverDetailsApiModel>>()
                   ?? new List<DriverDetailsApiModel>();
        }

        public async Task ApproveDriverAsync(Guid driverId, string token)
        {
            SetToken(token);

            var response = await _httpClient.PutAsync(
                $"{_baseUrl}/admin/approve/{driverId}",
                null);

            await EnsureSuccessAsync(response);
        }

        public async Task RejectDriverAsync(Guid driverId, string token)
        {
            SetToken(token);

            var response = await _httpClient.PutAsync(
                $"{_baseUrl}/admin/reject-driver/{driverId}",
                null);

            await EnsureSuccessAsync(response);
        }

        public async Task DiscardDriverAsync(Guid driverId, string token)
        {
            SetToken(token);

            var response = await _httpClient.PutAsync(
                $"{_baseUrl}/admin/discard-driver/{driverId}",
                null);

            await EnsureSuccessAsync(response);
        }
    }
}