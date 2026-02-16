namespace AssetManagementSystemWebApp.ApiModels.Asset
{
    public class UpdateBookDetailsApiModel
    {
        public string assetType => "book"; 

        public string Name { get; set; }
        public string Author { get; set; }
        public DateTime PublishDate { get; set; }
    }
}
