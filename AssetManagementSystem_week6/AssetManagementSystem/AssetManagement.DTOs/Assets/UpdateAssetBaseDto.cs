using System.ComponentModel.DataAnnotations;

namespace AssetManagement.DTOs.Assets
{

    public class UpdateAssetBaseDto
    {
        [Required(ErrorMessage = "Asset name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Asset name must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9,_\- ]+$", ErrorMessage = "Only letters, numbers, spaces, comma (,), dash (-) and underscore (_) are allowed")]
        public string Name { get; set; }
    }

}
