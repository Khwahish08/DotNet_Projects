using AssetManagementSystemWebAPI.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetManagementSystemWebAPI.Models
{
    public class SoftwareLicense
    {
        [Key]
        public int SoftwareLicenseId { get; set; }

        [Required(ErrorMessage = "Software name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        [RegularExpression(@"^[A-Za-z0-9\s.-]+$", ErrorMessage = "Name can contain letters, numbers, spaces, dot and hyphen only")]
        public string Name { get; set; }

        [Required(ErrorMessage = "License key is required")]
        [StringLength(50, ErrorMessage = "License key cannot exceed 50 characters")]
        public string LicenseKey { get; set; }

        [Required]
        [FutureDate(ErrorMessage = "Expiry date must be in the future")]
        public DateTime ExpiryDate { get; set; }



        [ForeignKey("Asset")]
        public int AssetId { get; set; }

        public Asset Asset { get; set; }

    }
}
