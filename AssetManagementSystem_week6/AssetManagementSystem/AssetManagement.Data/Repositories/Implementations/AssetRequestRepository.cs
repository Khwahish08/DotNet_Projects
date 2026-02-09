using AssetManagement.Data.Context;
using AssetManagement.Data.Repositories.Interfaces;
using AssetManagement.Models.Enums;
using AssetManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.Data.Repositories.Implementations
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

        public async Task<List<AssetRequest>> GetPendingRequestsAsync()
        {
            return await _context.AssetRequests
                .Where(r => r.Status == RequestStatus.Pending)
                .Include(r => r.Asset)
                    .ThenInclude(a => a.Book)
                .Include(r => r.Asset)
                    .ThenInclude(a => a.Hardware)
                .Include(r => r.Asset)
                    .ThenInclude(a => a.SoftwareLicense)
                .Include(r => r.User)
                .ToListAsync();
        }

        public async Task<AssetRequest> GetByIdAsync(int requestId, bool includeAsset = false)
        {
            var query = _context.AssetRequests.AsQueryable();

            if (includeAsset)
                query = query.Include(r => r.Asset);

            return await query.FirstOrDefaultAsync(r => r.AssetRequestId == requestId);
        }

        public async Task UpdateAsync(AssetRequest request)
        {
            _context.AssetRequests.Update(request);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<AssetRequest>> GetRequestsByUserAsync(int userId)
        {
            return await _context.AssetRequests
                .Where(r => r.UserId == userId)
                .Include(r => r.Asset)
                    .ThenInclude(a => a.Book)
                .Include(r => r.Asset)
                    .ThenInclude(a => a.Hardware)
                .Include(r => r.Asset)
                    .ThenInclude(a => a.SoftwareLicense)
                .Include(r => r.User)
                .Include(r => r.Asset.AssignedToUser)
                .ToListAsync();
        }

    }


}

