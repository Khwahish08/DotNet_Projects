using AssetManagementSystemWebApp.Services.Interfaces;
using AssetManagementSystemWebApp.ApiModels.Auth;
using Microsoft.AspNetCore.Identity.Data;
using AssetManagementSystemWebApp.ViewModels.Auth;

namespace AssetManagmentSystemWebApp.Services.Implementations
{
    public class AuthApiService : IAuthApiService
    {
        private readonly HttpClient _httpClient;

        public AuthApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> RegisterAsync(RegisterViewModel model)
        {
            var request = new RegisterApiModel
            {
                FullName = model.FullName,
                Email = model.Email,
                Password = model.Password
            };

            var response = await _httpClient
                .PostAsJsonAsync("auth/signup", request);

            return response.IsSuccessStatusCode;
        }

        public async Task<AuthResponseApiModel?> LoginAsync(LoginViewModel model)
        {
            var request = new LoginRequest
            {
                Email = model.Email,
                Password = model.Password
            };

            var response = await _httpClient
                .PostAsJsonAsync("auth/login", request);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content
                .ReadFromJsonAsync<AuthResponseApiModel>();
        }
    }
}
