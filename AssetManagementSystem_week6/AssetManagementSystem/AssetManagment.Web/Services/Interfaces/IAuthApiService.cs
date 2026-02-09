using AssetManagement.DTOs.Auth;
using AssetManagment.Web.ViewModels;

namespace AssetManagment.Web.Services.Interfaces
{
    public interface IAuthApiService
    {
        Task<LoginResultDto?> LoginAsync(LoginViewModel model);
        Task<bool> SignupAsync(SignupViewModel model);
    }
}
