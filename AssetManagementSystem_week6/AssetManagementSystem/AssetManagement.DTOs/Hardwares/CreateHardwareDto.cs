using AssetManagement.DTOs.Assets;
using System.ComponentModel.DataAnnotations;

namespace AssetManagement.DTOs.Hardwares
{
    public class CreateHardwareDto : CreateAssetBaseDto
    {
        [Required(ErrorMessage = "Asset name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Asset name must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9,_\- ]+$", ErrorMessage = "Only letters, numbers, spaces, comma (,), dash (-) and underscore (_) are allowed")]
        public string Name { get; set; }  

        [Required(ErrorMessage = "This field is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Manufacturer must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9- ]+$", ErrorMessage = "Only letters, numbers, and dash (-) are allowed")]
        public string Manufacturer { get; set; }

        [Required(ErrorMessage = "This field is required")]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Only numbers are allowed")]
        public int WarrantyYears { get; set; }
    }

}
