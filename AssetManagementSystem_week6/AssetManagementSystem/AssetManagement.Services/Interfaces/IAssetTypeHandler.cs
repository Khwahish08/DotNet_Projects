namespace AssetManagement.Services.Interfaces
{
    public interface IAssetTypeHandler
    {
        int AssetTypeId { get; }

        Task<IEnumerable<int>> SearchAssetIdsByNameAsync(string name);
        Task CreateAsync(int assetId, object details);
        Task UpdateAsync(int assetId, object details);
        Task<object> GetDetailsAsync(int assetId);
    }
}
