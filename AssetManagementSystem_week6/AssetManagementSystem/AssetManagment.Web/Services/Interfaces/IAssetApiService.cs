using AssetManagement.DTOs.Assets;
using AssetManagment.Web.ViewModels;

namespace AssetManagment.Web.Services.Interfaces
{
    public interface IAssetApiService
    {
        Task<List<AssetResponseDto>> GetAssetsAsync(string jwtToken);
        Task AddBookAsync(CreateBookDto dto, string jwtToken);
        Task AddHardwareAsync(CreateHardwareDto dto, string jwtToken);
        Task AddSoftwareAsync(CreateSoftwareDto dto, string jwtToken);
        Task<bool> UpdateBookAsync(string assetCode, UpdateBookDto dto, string jwtToken);
        Task<bool> UpdateHardwareAsync(string assetCode, UpdateHardwareDto dto, string jwtToken);
        Task<bool> UpdateSoftwareAsync(string assetCode, UpdateSoftwareDto dto, string jwtToken);
        Task<UpdateSoftwareDto?> GetSoftwareForEditAsync(string assetCode, string jwtToken);
        Task<UpdateHardwareDto?> GetHardwareForEditAsync(string assetCode, string jwtToken);
        Task<UpdateBookDto?> GetBookForEditAsync(string assetCode, string jwtToken);
        Task<bool> DeleteAssetAsync(string assetCode, string jwtToken);
        Task<List<AssetResponseDto>> GetAvailableAssetsAsync(string jwtToken);
        Task<List<AssignedAssetDto>> GetAssignedAssetsForAdminAsync(string jwtToken);
        Task<bool> UnassignAssetAsync(UnassignAssetDto dto, string jwtToken);
        Task<List<AssetResponseDto>> SearchAssetsAsync(string keyword, string jwtToken);
        Task<List<AssetResponseDto>> SearchAssetsForAdminAsync(string keyword, string jwtToken);


    }
}
