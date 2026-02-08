using AssetManagement.DTOs.Assets;
using AssetManagement.DTOs.Requests;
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
        Task<AssetSearchResultDto> SearchAssetsAsync(string keyword);

        Task<List<AssetResponseDto>> GetAllAssetsAsync();

        Task AssignAssetByCodeAsync(string assetCode, string userEmail);

        Task UnassignAssetAsync(string assetCode);

        Task RequestAssetAsync(string assetCode, int userId);
       
        Task<IEnumerable<Asset>> GetAssetsByUserAsync(int userId);
        Task<IEnumerable<Asset>> GetAllAssignedAssetsAsync();
        Task UpdateBookAsync(string assetCode, UpdateBookDto dto);
        Task UpdateSoftwareAsync(string assetCode, UpdateSoftwareDto dto);
        Task UpdateHardwareAsync(string assetCode, UpdateHardwareDto dto);
        Task<List<AssignedAssetDto>> GetAssignedAssetsForAdminAsync();
        Task<List<AssetRequestDto>> GetPendingRequestsAsync();

    }
}
