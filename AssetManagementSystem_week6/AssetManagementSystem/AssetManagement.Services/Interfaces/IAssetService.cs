using AssetManagement.DTOs.Assets;

namespace AssetManagement.Services.Interfaces
{
    public interface IAssetService
    {
        Task<string> AddAssetAsync(AssetDto dto);
        Task UpdateAssetAsync(UpdateAssetDto dto);
        Task<IEnumerable<AssetResponseDto>> SearchByNameAsync(string name);
        Task<AssetResponseDto> GetByCodeAsync(string assetCode);
        Task<IEnumerable<AssetResponseDto>> GetAllAssetsAsync();
        Task<IEnumerable<AssetResponseDto>> GetAllAvailableAssetsAsync();
        Task DeleteAssetAsync(string assetCode);
    }
}
