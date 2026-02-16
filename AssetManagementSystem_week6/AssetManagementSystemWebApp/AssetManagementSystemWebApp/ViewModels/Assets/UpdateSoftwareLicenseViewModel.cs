using AssetManagementSystemWebApp.Validations;
using System.ComponentModel.DataAnnotations;

namespace AssetManagementSystemWebApp.ViewModels.Assets
{
    public class UpdateSoftwareLicenseViewModel
    {
        public string AssetCode { get; set; }

        [Required(ErrorMessage = "Asset name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Asset name must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9,_\- ]+$", ErrorMessage = "Only letters, numbers, spaces, comma (,), dash (-) and underscore (_) are allowed")]
        public string Name { get; set; }

        [Required(ErrorMessage = "This field is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "License Key must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9,_\- ]+$", ErrorMessage = "Only letters, numbers, comma (,), dash (-) and underscore (_) are allowed")]
        public string LicenseKey { get; set; }

        [Required(ErrorMessage = "Expiry date is required")]
        [FutureDate(ErrorMessage = "Expiry date must be in the future")]
        [DataType(DataType.Date)]
        public DateTime ExpiryDate { get; set; }
    }
}
