namespace AssetManagementSystemWebApp.ApiModels.Asset
{
    public class CreateSoftwareApiModel
    {
        public int AssetTypeId { get; set; } = 3;

        public string Name { get; set; }
        public string LicenseKey { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
