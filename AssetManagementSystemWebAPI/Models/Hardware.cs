using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetManagementSystemWebAPI.Models
{
    public class Hardware
    {
        [Key]
        public int HardwareId {  get; set; }
        [Required(ErrorMessage = "Hardware name is required")]
        [StringLength(100, ErrorMessage = "Hardware name cannot exceed 100 characters")]
        [RegularExpression(
            @"^[A-Za-z0-9\s.-]+$",
            ErrorMessage = "Hardware name can contain letters, numbers, spaces, dot and hyphen only")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Manufacturer is required")]
        [StringLength(100, ErrorMessage = "Manufacturer name cannot exceed 100 characters")]
        [RegularExpression(
            @"^[A-Za-z\s]+$",
            ErrorMessage = "Manufacturer must contain only alphabets")]
        public string Manufacturer { get; set; }

        [Required(ErrorMessage = "Warranty years is required")]
        [Range(1, 20, ErrorMessage = "Warranty years must be between 1 and 20")]
        public int WarrantyYears { get; set; }


        [ForeignKey("Asset")]
        public int AssetId { get; set; }

        public Asset Asset { get; set; }

    }
}
