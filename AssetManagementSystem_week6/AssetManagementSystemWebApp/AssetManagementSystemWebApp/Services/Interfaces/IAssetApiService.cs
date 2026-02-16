using AssetManagementSystemWebApp.ViewModels.Assets;

namespace AssetManagementSystemWebApp.Services.Interfaces
{
    public interface IAssetApiService
    {
        Task<List<AssetViewModel>> GetAllAsync();
        Task<List<AssetViewModel>> GetAvailableAsync();
        Task<bool> DeleteAsync(string assetCode);
        Task<string?> CreateHardwareAsync(CreateHardwareViewModel model);
        Task<string?> CreateBookAsync(CreateBookViewModel model);
        Task<string?> CreateSoftwareLicenseAsync(CreateSoftwareLicenseViewModel model);
        
        Task<bool> UpdateBookAsync(UpdateBookViewModel model);
        Task<bool> UpdateHardwareAsync(UpdateHardwareViewModel model);
        Task<bool> UpdateSoftwareAsync(UpdateSoftwareLicenseViewModel model);
        Task<List<AssetViewModel>> SearchByNameAsync(string name);
        Task<AssetViewModel?> GetByCodeAsync(string assetCode);

    }
}
