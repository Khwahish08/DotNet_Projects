using TaxiBookingSystemWeb.Models.ApiModels.Auth;
using TaxiBookingSystemWeb.Models.ViewModels.Auth;

namespace TaxiBookingSystemWeb.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseModel?> LoginAsync(LoginViewModel model);
        Task<bool> RegisterPassengerAsync(RegisterUserViewModel model);
        Task<bool> RegisterDriverAsync(RegisterUserViewModel model);
        Task LogoutAsync(string? role, string? token);
    }
}
