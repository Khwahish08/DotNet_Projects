using AssetManagement.DTOs.Assets;
using AssetManagment.Web.Services.Interfaces;
using AssetManagment.Web.ViewModels;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;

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

        public async Task<List<AssetViewModel>> GetAssetsAsync(string jwtToken)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"{_baseUrl}/assets"
            );

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", jwtToken);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                return new List<AssetViewModel>();

            return await response.Content
                .ReadFromJsonAsync<List<AssetViewModel>>() ?? new();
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

    }
}
