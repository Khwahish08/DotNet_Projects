namespace AssetManagementSystemWebApp.ApiModels.Asset
{
    public class CreateHardwareApiModel
    {
            public int AssetTypeId { get; set; } = 2;

            public string Name { get; set; }
            public string Manufacturer { get; set; }
            public int WarrantyYears { get; set; }
    }
}
