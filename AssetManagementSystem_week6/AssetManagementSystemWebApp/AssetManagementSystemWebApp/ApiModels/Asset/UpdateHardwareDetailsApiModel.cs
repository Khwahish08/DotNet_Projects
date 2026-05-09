namespace AssetManagementSystemWebApp.ApiModels.Asset
{
    public class UpdateHardwareDetailsApiModel
    {
        public string assetType => "hardware";

        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public int WarrantyYears { get; set; }
    }
}
