using AssetManagement.DTOs.Assets;
using AssetManagment.Web.Services.Interfaces;
using AssetManagment.Web.ViewModels;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace AssetManagment.Web.Services.Implementations
{
    public class AssetApiService : IAssetApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public AssetApiService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _baseUrl = config["ApiSettings:BaseUrl"];
        }

        public async Task<List<AssetResponseDto>> GetAssetsAsync(string jwtToken)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"{_baseUrl}/assets"
            );

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", jwtToken);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                return new List<AssetResponseDto>();

            return await response.Content
                .ReadFromJsonAsync<List<AssetResponseDto>>() ?? new();
        }

        public async Task AddBookAsync(CreateBookDto dto, string jwtToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/assets/book")
            {
                Content = JsonContent.Create(dto)
            };

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", jwtToken);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
        }

        public async Task AddHardwareAsync(CreateHardwareDto dto, string jwtToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/assets/hardware")
            {
                Content = JsonContent.Create(dto)
            };

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", jwtToken);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
        }

        public async Task AddSoftwareAsync(CreateSoftwareDto dto, string jwtToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/assets/software")
            {
                Content = JsonContent.Create(dto)
            };

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", jwtToken);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
        }

        public async Task<bool> UpdateBookAsync(string assetCode, UpdateBookDto dto, string jwtToken)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Put,
                $"{_baseUrl}/assets/book/{assetCode}"
            );

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", jwtToken);

            request.Content = JsonContent.Create(dto);

            var response = await _httpClient.SendAsync(request);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateHardwareAsync(string assetCode, UpdateHardwareDto dto, string jwtToken)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Put,
                $"{_baseUrl}/assets/hardware/{assetCode}"
            );

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", jwtToken);

            request.Content = JsonContent.Create(dto);

            var response = await _httpClient.SendAsync(request);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateSoftwareAsync(string assetCode, UpdateSoftwareDto dto, string jwtToken)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Put,
                $"{_baseUrl}/assets/software/{assetCode}"
            );

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", jwtToken);

            request.Content = JsonContent.Create(dto);

            var response = await _httpClient.SendAsync(request);
            return response.IsSuccessStatusCode;
        }

        public async Task<UpdateBookDto?> GetBookForEditAsync(string assetCode, string jwtToken)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"{_baseUrl}/assets/book/{assetCode}"
            );

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", jwtToken);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content
                .ReadFromJsonAsync<UpdateBookDto>();
        }

        public async Task<UpdateHardwareDto?> GetHardwareForEditAsync(string assetCode, string jwtToken)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"{_baseUrl}/assets/hardware/{assetCode}"
            );

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", jwtToken);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content
                .ReadFromJsonAsync<UpdateHardwareDto>();
        }

        public async Task<UpdateSoftwareDto?> GetSoftwareForEditAsync(string assetCode, string jwtToken)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"{_baseUrl}/assets/software/{assetCode}"
            );

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", jwtToken);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content
                .ReadFromJsonAsync<UpdateSoftwareDto>();
        }

        public async Task<bool> DeleteAssetAsync(string assetCode, string jwtToken)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Delete,
                $"{_baseUrl}/assets/{assetCode}"
            );

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", jwtToken);

            var response = await _httpClient.SendAsync(request);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<AssetResponseDto>> GetAvailableAssetsAsync(string jwtToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/assets/available");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                return new List<AssetResponseDto>();

            return await response.Content.ReadFromJsonAsync<List<AssetResponseDto>>() ?? new List<AssetResponseDto>();
        }

        public async Task<List<AssignedAssetDto>> GetAssignedAssetsForAdminAsync(string jwtToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/assets/assigned");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);

            using var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"API call failed: {content}");
            }

            var json = await response.Content.ReadAsStringAsync();
            var assets = JsonSerializer.Deserialize<List<AssignedAssetDto>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return assets ?? new List<AssignedAssetDto>();
        }

        public async Task<bool> UnassignAssetAsync(UnassignAssetDto dto, string jwtToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Put, $"{_baseUrl}/assets/unassign");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);
            request.Content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");

            using var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"API call failed: {response.StatusCode} - {content}");
            }

            return true;
        }

        public async Task<List<AssetResponseDto>> SearchAssetsAsync(string keyword, string jwtToken)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"{_baseUrl}/assets/search?keyword={Uri.EscapeDataString(keyword)}"
            );

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", jwtToken);

            using var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                return new List<AssetResponseDto>();

            return await response.Content
                .ReadFromJsonAsync<List<AssetResponseDto>>()
                ?? new List<AssetResponseDto>();
        }

        public async Task<List<AssetResponseDto>> SearchAssetsForAdminAsync(string keyword, string jwtToken)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"{_baseUrl}/assets/search?keyword={Uri.EscapeDataString(keyword)}"
            );

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", jwtToken);

            using var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                return new();

            return await response.Content
                .ReadFromJsonAsync<List<AssetResponseDto>>() ?? new();
        }

    }
}
