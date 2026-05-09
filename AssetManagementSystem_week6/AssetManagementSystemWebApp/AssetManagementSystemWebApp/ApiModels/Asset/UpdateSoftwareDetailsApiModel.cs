namespace AssetManagementSystemWebApp.ApiModels.Asset
{
    public class UpdateSoftwareDetailsApiModel
    {
        public string assetType => "software";

        public string Name { get; set; }
        public string LicenseKey { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
