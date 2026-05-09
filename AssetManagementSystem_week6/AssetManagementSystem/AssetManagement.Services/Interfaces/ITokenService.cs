using AssetManagement.Models.Entities;

namespace AssetManagement.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
