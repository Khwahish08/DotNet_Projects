namespace AssetManagementSystemWebApp.ApiModels.Asset
{
    public class BookDetailsApiModel : AssetDetailsApiModel
    {
        public string Name { get; set; }
        public string Author { get; set; }
        public DateTime PublishDate { get; set; }
    }
}
