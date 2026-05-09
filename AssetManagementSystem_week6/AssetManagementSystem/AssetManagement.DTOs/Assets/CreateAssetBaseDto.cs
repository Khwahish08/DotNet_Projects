namespace AssetManagement.DTOs.Assets
{
    public abstract class CreateAssetBaseDto
    {
        public int AssetTypeId { get; set; }
        public object AssetDetails { get; set; }
    }
}
