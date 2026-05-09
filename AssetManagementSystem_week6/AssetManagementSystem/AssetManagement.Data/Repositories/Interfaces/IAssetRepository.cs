using AssetManagement.Models.Entities;
using AssetManagement.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.Data.Repositories.Interfaces
{
    public interface IAssetRepository
    {
        Task AddAsync(Asset asset);
        Task UpdateAsync(Asset asset);
        Task DeleteAsync(Asset asset);

        Task<Asset?> GetByIdAsync(int assetId);
        Task<Asset?> GetByCodeAsync(string assetCode);
        Task<IEnumerable<Asset>> GetAllAssignedAsync();
        Task<IEnumerable<Asset>> GetAllUnassignedAssetsAsync();
        Task<IEnumerable<Asset>> GetByUserIdAsync(int userId);

        Task<IEnumerable<Book>> GetBooksAsync();
        Task<IEnumerable<Hardware>> GetHardwaresAsync();
        Task<IEnumerable<SoftwareLicense>> GetSoftwareLicensesAsync();

        Task SaveChangesAsync();
        Task AddBookAsync(Book book);
        Task AddHardwareAsync(Hardware hardware);
        Task AddSoftwareAsync(SoftwareLicense software);
        Task<string?> GetLastAssetCodeAsync(AssetType assetType);
        Task<List<Asset>> GetAllAssetsWithDetailsAsync();

        Task<Book?> GetBookByAssetIdAsync(int assetId);
        Task<Asset?> GetBookAssetByCodeAsync(string assetCode);
        Task<Asset?> GetHardwareAssetByCodeAsync(string assetCode);
        Task<Asset?> GetSoftwareAssetByCodeAsync(string assetCode);

        Task<SoftwareLicense?> GetSoftwareByCodeAsync(string assetCode);
        Task<Hardware?> GetHardwareByCodeAsync(string assetCode);
        Task<Book?> GetBookByCodeAsync(string assetCode);

        Task<List<Asset>> SearchByNameAsync(string keyword);
    }
}
