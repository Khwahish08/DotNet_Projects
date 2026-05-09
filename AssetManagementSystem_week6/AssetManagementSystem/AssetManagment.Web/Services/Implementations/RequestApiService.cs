using AssetManagement.DTOs.Assets;
using AssetManagement.DTOs.Requests;
using AssetManagment.Web.Services.Interfaces;
using System.Net.Http.Headers;
using System.Text.Json;


namespace AssetManagment.Web.Services.Implementations
{
    public class RequestApiService: IRequestApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public RequestApiService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _baseUrl = config["ApiSettings:BaseUrl"];
        }

        public async Task RequestAssetAsync(CreateAssetRequestDto dto, string jwtToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/requests");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);
            request.Content = JsonContent.Create(dto);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Request failed: {error}");
            }
        }

        public async Task<List<AssetRequestDto>> GetPendingRequestsAsync(string jwtToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/requests/pending");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<AssetRequestDto>>() ?? new List<AssetRequestDto>();
        }

        public async Task ApproveRequestAsync(int requestId, string jwtToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Put, $"{_baseUrl}/requests/{requestId}/approve");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
        }

        public async Task RejectRequestAsync(int requestId, string jwtToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Put, $"{_baseUrl}/requests/{requestId}/reject");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
        }

        public async Task<IEnumerable<AssetRequestDto>> GetMyRequestsAsync(string jwtToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/requests/my-requests");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);

            using var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"API call failed: {content}");
            }

            var json = await response.Content.ReadAsStringAsync();
            var requests = JsonSerializer.Deserialize<IEnumerable<AssetRequestDto>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return requests ?? new List<AssetRequestDto>();
        }

    }
}
