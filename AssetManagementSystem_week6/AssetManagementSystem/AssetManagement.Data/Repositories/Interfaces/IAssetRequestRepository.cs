using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AssetManagement.Models.Entities;

namespace AssetManagement.Data.Repositories.Interfaces
{
    public interface IAssetRequestRepository
    {
        Task AddAsync(AssetRequest request);
        Task<AssetRequest?> GetPendingRequestAsync(int assetId, int userId);
        Task SaveChangesAsync();
        Task<List<AssetRequest>> GetPendingRequestsAsync();

        Task<AssetRequest> GetByIdAsync(int requestId, bool includeAsset = false);
        Task UpdateAsync(AssetRequest request);
        Task<IEnumerable<AssetRequest>> GetRequestsByUserAsync(int userId);
    }
}
