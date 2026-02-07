using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AssetManagement.Models.Entities;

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
        Task<IEnumerable<Asset>> GetByUserIdAsync(int userId);

        Task<IEnumerable<Book>> GetBooksAsync();
        Task<IEnumerable<Hardware>> GetHardwaresAsync();
        Task<IEnumerable<SoftwareLicense>> GetSoftwareLicensesAsync();

        Task SaveChangesAsync();
    }
}
