using AssetManagement.DTOs.Assets;
using AssetManagement.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.Services.Interfaces
{
    public interface IAssetService
    {
        Task AddAssetAsync(CreateAssetDto dto);
        Task UpdateAssetAsync(UpdateAssetDto dto);
        Task DeleteAssetAsync(string assetCode);
        Task<object> SearchAssetsAsync(string keyword);

        Task<object> GetAllAssetsAsync();


        Task AssignAssetAsync(int assetId, int userId);
        Task UnassignAssetAsync(string assetCode);

        Task RequestAssetAsync(string assetCode, int userId);
        Task AssignAssetByCodeAsync(string assetCode, int userId);

        Task<IEnumerable<Asset>> GetAssetsByUserAsync(int userId);
        Task<IEnumerable<Asset>> GetAllAssignedAssetsAsync();
    }
}
