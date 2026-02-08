using AssetManagementSystemWebAPI.Models;

namespace AssetManagementSystemWebAPI.Repositories.Interfaces
{
    public interface IAssetRequestRepository
    {
        Task AddAsync(AssetRequest request);
        Task<AssetRequest?> GetPendingRequestAsync(int assetId, int userId);
        Task SaveChangesAsync();
    }
}
