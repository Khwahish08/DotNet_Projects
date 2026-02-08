using AssetManagement.Models.Enums;
using AssetManagement.DTOs.Validations;
using System.ComponentModel.DataAnnotations;

namespace AssetManagement.DTOs.Assets
{
    public class CreateAssetDto
    {
        [Required]
        [EnumDataType(typeof(AssetType))]
        public AssetType AssetType { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public string? Author { get; set; }
        public DateTime? PublishDate { get; set; }

        public string? Manufacturer { get; set; }
        public int? WarrantyYears { get; set; }

        public string? LicenseKey { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

}
