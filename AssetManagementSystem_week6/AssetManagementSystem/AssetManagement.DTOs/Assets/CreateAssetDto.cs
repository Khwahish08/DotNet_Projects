using AssetManagement.Models.Enums;
using AssetManagement.DTOs.Validations;
using System.ComponentModel.DataAnnotations;

namespace AssetManagement.DTOs.Assets
{
    public class CreateAssetDto
    {
        [Required]
        [StringLength(20)]
        public string AssetCode { get; set; }

        [Required]
        [EnumDataType(typeof(AssetType))]
        public AssetType AssetType { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public string? Author { get; set; }

        [PastDate(ErrorMessage = "Publish date must be in the past")]
        public DateTime? PublishDate { get; set; }

        public string? Manufacturer { get; set; }

        [Range(1, 20)]
        public int? WarrantyYears { get; set; }

        public string? LicenseKey { get; set; }

        [FutureDate(ErrorMessage = "Expiry date must be in the future")]
        public DateTime? ExpiryDate { get; set; }
    }
}
