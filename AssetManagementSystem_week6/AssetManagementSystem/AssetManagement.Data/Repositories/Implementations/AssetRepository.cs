using AssetManagement.Data.Context;
using AssetManagement.Data.Repositories.Interfaces;
using AssetManagement.Models.Entities;
using AssetManagement.Models.Enums;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.Data.Repositories.Implementations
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
        {
            return await _context.Assets
                .Where(a => a.IsAssigned)
                .Include(a => a.AssignedToUser) 
                .Include(a => a.Book)           
                .Include(a => a.Hardware)       
                .Include(a => a.SoftwareLicense)
                .ToListAsync();
        }


        public async Task<IEnumerable<Asset>> GetByUserIdAsync(int userId)
        {
            return await _context.Assets
                .Where(a => a.AssignedToUserId == userId)
                .Include(a => a.AssignedToUser)
                .Include(a => a.Book)
                .Include(a => a.Hardware)
                .Include(a => a.SoftwareLicense)
                .ToListAsync();
        }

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

        public async Task AddBookAsync(Book book)
        {
            _context.Books.Add(book);
        }
        
        public async Task AddHardwareAsync(Hardware hardware)
        {
            _context.Hardwares.Add(hardware);
        }

        public async Task AddSoftwareAsync(SoftwareLicense software)
        {
            _context.SoftwareLicenses.Add(software);
        }

        public async Task<string?> GetLastAssetCodeAsync(AssetType assetType)
        {
            return await _context.Assets
                .Where(a => a.AssetType == assetType)
                .OrderByDescending(a => a.AssetId)
                .Select(a => a.AssetCode)
                .FirstOrDefaultAsync();
        }

        public async Task<Book?> GetBookByAssetIdAsync(int assetId)
        {
            return await _context.Books
                .FirstOrDefaultAsync(b => b.AssetId == assetId);
        }

        public async Task<Asset?> GetBookAssetByCodeAsync(string assetCode)
        {
            return await _context.Assets
                .Include(a => a.Book)
                .FirstOrDefaultAsync(a =>
                    a.AssetCode == assetCode &&
                    a.AssetType == AssetType.Book);
        }

        public async Task<Asset?> GetHardwareAssetByCodeAsync(string assetCode)
        {
            return await _context.Assets
                .Include(a => a.Hardware)
                .FirstOrDefaultAsync(a =>
                    a.AssetCode == assetCode &&
                    a.AssetType == AssetType.Hardware);
        }

        public async Task<Asset?> GetSoftwareAssetByCodeAsync(string assetCode)
        {
            return await _context.Assets
                .Include(a => a.SoftwareLicense)
                .FirstOrDefaultAsync(a =>
                    a.AssetCode == assetCode &&
                    a.AssetType == AssetType.SoftwareLicense);
        }

        public async Task<IEnumerable<Asset>> GetAllUnassignedAssetsAsync()
    {
        return await _context.Assets
            .Where(a => !a.IsAssigned)                 
            .Include(a => a.Book)                      
            .Include(a => a.Hardware)
            .Include(a => a.SoftwareLicense)
            .ToListAsync();
    }
        public async Task<List<Asset>> GetAllAssetsWithDetailsAsync()
    {
        return await _context.Assets
            .Include(a => a.Book)
            .Include(a => a.Hardware)
            .Include(a => a.SoftwareLicense)
            .Include(a => a.AssignedToUser) 
            .ToListAsync();
    }
        public async Task<Book?> GetBookByCodeAsync(string assetCode)
        {
            return await _context.Books
                .Include(b => b.Asset)
                .FirstOrDefaultAsync(b => b.Asset.AssetCode == assetCode);
        }

        public async Task<Hardware?> GetHardwareByCodeAsync(string assetCode)
        {
            return await _context.Hardwares
                .Include(h => h.Asset)
                .FirstOrDefaultAsync(h => h.Asset.AssetCode == assetCode);
        }

        public async Task<SoftwareLicense?> GetSoftwareByCodeAsync(string assetCode)
        {
            return await _context.SoftwareLicenses
                .Include(s => s.Asset)
                .FirstOrDefaultAsync(s => s.Asset.AssetCode == assetCode);
        }

        public async Task<List<Asset>> SearchByNameAsync(string keyword)
        {
            return await _context.Assets
                .Include(a => a.Book)
                .Include(a => a.Hardware)
                .Include(a => a.SoftwareLicense)
                .Where(a =>
                    (a.Book != null && a.Book.Name.Contains(keyword)) ||
                    (a.Hardware != null && a.Hardware.Name.Contains(keyword)) ||
                    (a.SoftwareLicense != null && a.SoftwareLicense.Name.Contains(keyword))
                )
                .ToListAsync();
        }


    }
}
