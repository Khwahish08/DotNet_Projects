using TaxiBookingSystemWeb.Services.Interfaces;
using TaxiBookingSystemWeb.Models.ApiModels.Auth;
using TaxiBookingSystemWeb.Models.ViewModels.Auth;

namespace TaxiBookingSystemWeb.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private readonly IDriverService _driverService;

        public AuthService(IDriverService driverService, HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _baseUrl = config["ApiSettings:BaseUrl"];
            _driverService = driverService;
        }

        public async Task<LoginResponseModel?> LoginAsync(LoginViewModel model)
        {
            var response = await _httpClient.PostAsJsonAsync(
                $"{_baseUrl}/auth/login",
                model
            );

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<LoginResponseModel>();
        }

        public async Task<bool> RegisterPassengerAsync(RegisterUserViewModel model)
        {
            var request = new RegisterUserApiModel
            {
                FullName = model.FullName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Password = model.Password,
                Role = "Passenger"
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"{_baseUrl}/auth/register",
                request
            );

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> RegisterDriverAsync(RegisterUserViewModel model)
        {
            var request = new RegisterUserApiModel
            {
                FullName = model.FullName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Password = model.Password,
                Role = "Driver"
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"{_baseUrl}/auth/register",
                request
            );

            return response.IsSuccessStatusCode;
        }

        public async Task LogoutAsync(string? role, string? token)
        {
            if (role == "Driver" && !string.IsNullOrEmpty(token))
            {
                 await _driverService.GoOfflineAsync(token);
            }
        }
    }
}

