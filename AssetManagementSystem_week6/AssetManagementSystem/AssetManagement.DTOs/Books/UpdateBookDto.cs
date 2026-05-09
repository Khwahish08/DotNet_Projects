using AssetManagement.DTOs.Assets;
using AssetManagement.DTOs.Validations;
using System.ComponentModel.DataAnnotations;

namespace AssetManagement.DTOs.Books
{
    public class UpdateBookDto : UpdateAssetBaseDto
    {
        [Required(ErrorMessage = "Author name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Author name must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Only letters are allowed")]
        public string Author { get; set; }

        [Required(ErrorMessage = "Publish date is required")]
        [PastDate(ErrorMessage = "Publish date must be in the past")]
        public DateTime PublishDate { get; set; }
    }

}
