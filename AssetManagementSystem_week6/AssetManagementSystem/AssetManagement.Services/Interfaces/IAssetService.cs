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
        Task AddBookAsync(CreateBookDto dto);
        Task AddHardwareAsync(CreateHardwareDto dto);
        Task AddSoftwareAsync(CreateSoftwareDto dto);
        Task UpdateAssetAsync(UpdateAssetDto dto);
        Task DeleteAssetAsync(string assetCode);
        Task<AssetSearchResultDto> SearchAssetsAsync(string keyword);

        Task AssignAssetByCodeAsync(string assetCode, int userId);

        Task UnassignAssetAsync(string assetCode);

        Task<IEnumerable<AssetDto>> GetAssetsByUserAsync(int userId);
        Task<IEnumerable<Asset>> GetAllAssignedAssetsAsync();
        Task UpdateBookAsync(string assetCode, UpdateBookDto dto);
        Task UpdateSoftwareAsync(string assetCode, UpdateSoftwareDto dto);
        Task UpdateHardwareAsync(string assetCode, UpdateHardwareDto dto);
        Task<List<AssignedAssetDto>> GetAssignedAssetsForAdminAsync();
        Task<List<AssetResponseDto>> GetAssetsForUserAsync(string role);

        Task<UpdateHardwareDto?> GetHardwareByCodeAsync(string assetCode);
        Task<UpdateSoftwareDto?> GetSoftwareByCodeAsync(string assetCode);

        Task<UpdateBookDto?> GetBookByCodeAsync(string assetCode);

    }
}
