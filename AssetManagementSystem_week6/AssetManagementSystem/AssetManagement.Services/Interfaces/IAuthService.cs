using AssetManagement.DTOs.Auth;

namespace AssetManagement.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
        Task RegisterAsync(RegisterDto dto);
    }
}
