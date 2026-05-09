using AssetManagement.DTOs.Auth;
using AssetManagment.Web.ViewModels;
using AssetManagment.Web.Services.Interfaces;

namespace AssetManagment.Web.Services.Implementations
{
    public class AuthApiService: IAuthApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public AuthApiService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _baseUrl = config["ApiSettings:BaseUrl"];
        }

        public async Task<LoginResultDto?> LoginAsync(LoginViewModel model)
        {
            var response = await _httpClient.PostAsJsonAsync(
                $"{_baseUrl}/auth/login",
                model
            );

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<LoginResultDto>();
        }

        public async Task<bool> SignupAsync(SignupViewModel model)
        {
            var response = await _httpClient.PostAsJsonAsync(
                $"{_baseUrl}/auth/signup",
                model
            );

            return response.IsSuccessStatusCode;
        }

    }
}
