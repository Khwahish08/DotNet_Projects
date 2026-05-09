using AssetManagementSystemWebAPI.Data;
using AssetManagementSystemWebAPI.Models;
using AssetManagementSystemWebAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace AssetManagementSystemWebAPI.Repositories.Implementations
{
    public class AssetRepository : IAssetRepository
    {
        private readonly AppDbContext _context;

        public AssetRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Asset asset)
            => await _context.Assets.AddAsync(asset);

        public async Task UpdateAsync(Asset asset)
            => _context.Assets.Update(asset);

        public async Task DeleteAsync(Asset asset)
            => _context.Assets.Remove(asset);

        public async Task<Asset?> GetByIdAsync(int assetId)
            => await _context.Assets.FindAsync(assetId);

        public async Task<Asset?> GetByCodeAsync(string assetCode)
        {
            return await _context.Assets
                .FirstOrDefaultAsync(a => a.AssetCode == assetCode);
        }

        public async Task<IEnumerable<Asset>> GetAllAssignedAsync()
            => await _context.Assets
                .Where(a => a.IsAssigned)
                .Include(a => a.AssignedToUser)
                .ToListAsync();

        public async Task<IEnumerable<Asset>> GetByUserIdAsync(int userId)
            => await _context.Assets
                .Where(a => a.AssignedToUserId == userId)
                .Include(a => a.AssignedToUser)
                .ToListAsync();

        public async Task<IEnumerable<Book>> GetBooksAsync()
            => await _context.Books
                .Include(b => b.Asset)
                .ThenInclude(a => a.AssignedToUser)
                .ToListAsync();

        public async Task<IEnumerable<Hardware>> GetHardwaresAsync()
            => await _context.Hardwares
                .Include(h => h.Asset)
                .ThenInclude(a => a.AssignedToUser)
                .ToListAsync();

        public async Task<IEnumerable<SoftwareLicense>> GetSoftwareLicensesAsync()
            => await _context.SoftwareLicenses
                .Include(s => s.Asset)
                .ThenInclude(a => a.AssignedToUser)
                .ToListAsync();

        public async Task SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }

}
