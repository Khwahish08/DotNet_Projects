namespace AssetManagementSystemWebAPI.DTOs
{
    public class AddBookDto
    {
        public string AssetCode { get; set; }
        public string Name { get; set; }
        public string Author { get; set; }
        public DateTime PublishDate { get; set; }
    }
}
