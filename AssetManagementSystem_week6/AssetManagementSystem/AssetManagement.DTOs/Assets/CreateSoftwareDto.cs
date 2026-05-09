using AssetManagement.DTOs.Validations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Assets
{
    public class CreateSoftwareDto : CreateAssetBaseDto
    {
        [Required(ErrorMessage = "This field is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "License Key must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9,_\- ]+$", ErrorMessage = "Only letters, numbers, comma (,), dash (-) and underscore (_) are allowed")]
        public string LicenseKey { get; set; }

        [Required(ErrorMessage = "Expiry date is required")]
        [FutureDate(ErrorMessage = "Expiry date must be in the future")]
        [DataType(DataType.Date)]
        public DateTime ExpiryDate { get; set; } = DateTime.Today;
    }
}
