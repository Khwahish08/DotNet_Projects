namespace AssetManagementSystemWebApp.ApiModels.Asset
{
    public class HardwareDetailsApiModel : AssetDetailsApiModel
    {

        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public int WarrantyYears { get; set; }
    }
}
