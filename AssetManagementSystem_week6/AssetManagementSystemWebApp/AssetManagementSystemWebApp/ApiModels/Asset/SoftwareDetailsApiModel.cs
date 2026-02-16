namespace AssetManagementSystemWebApp.ApiModels.Asset
{
    public class SoftwareDetailsApiModel : AssetDetailsApiModel
    {
        public string Name { get; set; }
        public string LicenseKey { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
