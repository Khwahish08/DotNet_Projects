namespace AssetManagementSystemWebApp.ApiModels.Asset
{
    public class CreateBookApiModel
    {
        public int AssetTypeId { get; set; } = 1;

        public string Name { get; set; } = null!;
        public string Author { get; set; } = null!;
        public DateTime PublishDate { get; set; }
    }
}
