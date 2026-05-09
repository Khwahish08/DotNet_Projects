using AssetManagementSystemWebApp.ApiModels.Request;
using AssetManagementSystemWebApp.Services.Interfaces;
using AssetManagementSystemWebApp.ViewModels.Requests;
using System.Net.Http.Headers;
using System.Text.Json;

namespace AssetManagementSystemWebApp.Services.Implementations
{
    public class RequestApiService : IRequestApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public RequestApiService(HttpClient httpClient,
                                 IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
        }

        private void AddJwtToken()
        {
            var token = _httpContextAccessor.HttpContext?
                .Session.GetString("JWToken");

            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<string?> CreateRequestAsync(CreateRequestViewModel model)
        {
            AddJwtToken();

            var request = new CreateAssetRequestApiModel
            {
                AssetCode = model.AssetCode
            };

            var response = await _httpClient
                .PostAsJsonAsync("requests", request);

            if (!response.IsSuccessStatusCode)
                return null;

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var result = await response.Content
                            .ReadFromJsonAsync<CreateRequestResponseApiModel>();

            return result?.RequestNumber;

        }

        public async Task<List<AssetRequestViewModel>> GetMyRequestsAsync()
        {
            AddJwtToken();

            var response = await _httpClient
                .GetAsync("requests/userRequests");

            if (!response.IsSuccessStatusCode)
                return new List<AssetRequestViewModel>();

            var apiData = await response.Content
                .ReadFromJsonAsync<List<AssetRequestResponseApiModel>>();

            return apiData!.Select(x => new AssetRequestViewModel
            {
                RequestNumber = x.RequestNumber,
                AssetCode = x.AssetCode,
                UserName = x.UserName,
                Status = x.Status,
                RequestDate = x.RequestDate,
                IssueDate = x.IssueDate,
                ReturnDate = x.ReturnDate
            }).ToList();
        }

        public async Task<List<AssetRequestViewModel>> GetAllRequestsAsync()
        {
            AddJwtToken();

            var response = await _httpClient
                .GetAsync("requests/all");

            if (!response.IsSuccessStatusCode)
                return new List<AssetRequestViewModel>();

            var apiData = await response.Content
                .ReadFromJsonAsync<List<AssetRequestResponseApiModel>>();

            return apiData!.Select(x => new AssetRequestViewModel
            {
                RequestNumber = x.RequestNumber,
                AssetCode = x.AssetCode,
                UserName = x.UserName,
                Status = x.Status,
                RequestDate = x.RequestDate,
                IssueDate = x.IssueDate,
                ReturnDate = x.ReturnDate
            }).ToList();
        }

        public async Task<bool> ApproveAsync(string requestNumber)
        {
            AddJwtToken();
            var response = await _httpClient
                .PutAsync($"requests/approve/{requestNumber}", null);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> RejectAsync(string requestNumber)
        {
            AddJwtToken();
            var response = await _httpClient
                .PutAsync($"requests/reject/{requestNumber}", null);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> CancelAsync(string requestNumber)
        {
            AddJwtToken();
            var response = await _httpClient
                .PutAsync($"requests/cancel/{requestNumber}", null);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UnassignAsync(string requestNumber)
        {
            AddJwtToken();
            var response = await _httpClient
                .PutAsync($"requests/unassign/{requestNumber}", null);

            return response.IsSuccessStatusCode;
        }
    }
}
