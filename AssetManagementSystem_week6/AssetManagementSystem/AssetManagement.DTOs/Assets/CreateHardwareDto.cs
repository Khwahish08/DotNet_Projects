using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Assets
{
    public class CreateHardwareDto : CreateAssetBaseDto
    {
        [Required(ErrorMessage = "This field is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Manufacturer must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9- ]+$", ErrorMessage = "Only letters, numbers, and dash (-) are allowed")]
        public string Manufacturer { get; set; }

        [Required(ErrorMessage = "This field is required")]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Only numbers are allowed")]
        public int WarrantyYears { get; set; }
    }

}
