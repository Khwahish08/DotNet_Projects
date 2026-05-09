using AssetManagementSystemWebAPI.Data;
using AssetManagementSystemWebAPI.Models;
using AssetManagementSystemWebAPI.Enums;
using AssetManagementSystemWebAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetManagementSystemWebAPI.Repositories.Implementations
{
    public class AssetRequestRepository : IAssetRequestRepository
    {
        private readonly AppDbContext _context;

        public AssetRequestRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(AssetRequest request)
            => await _context.AssetRequests.AddAsync(request);

        public async Task<AssetRequest?> GetPendingRequestAsync(int assetId, int userId)
        {
            return await _context.AssetRequests
                .FirstOrDefaultAsync(r =>
                    r.AssetId == assetId &&
                    r.UserId == userId &&
                    r.Status == RequestStatus.Pending);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }

}
