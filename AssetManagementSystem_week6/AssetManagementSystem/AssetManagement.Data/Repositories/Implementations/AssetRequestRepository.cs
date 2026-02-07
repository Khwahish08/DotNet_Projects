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
    }
}
