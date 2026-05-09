using AssetManagementSystemWebApp.ApiModels.Auth;
using AssetManagementSystemWebApp.ViewModels.Auth;

namespace AssetManagementSystemWebApp.Services.Interfaces
{
    public interface IAuthApiService
    {
        Task<bool> RegisterAsync(RegisterViewModel model);
        Task<AuthResponseApiModel?> LoginAsync(LoginViewModel model);
    }
}
