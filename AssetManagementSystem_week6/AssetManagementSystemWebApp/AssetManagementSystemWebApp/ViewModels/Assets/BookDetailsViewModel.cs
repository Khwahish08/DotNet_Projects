using AssetManagementSystemWebApp.Validations;
using System.ComponentModel.DataAnnotations;

namespace AssetManagementSystemWebApp.ViewModels.Assets
{
    public class BookDetailsViewModel
    {
        public string Name { get; set; }
        public string Author { get; set; }
        public DateTime PublishDate { get; set; }
    }
}
