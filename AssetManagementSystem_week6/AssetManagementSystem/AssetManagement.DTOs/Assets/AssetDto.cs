using System.ComponentModel.DataAnnotations;

namespace AssetManagement.DTOs.Assets
{
    public class AssetDto
    {
        [Required]
        public int AssetTypeId { get; set; }

        [Required]
        public object Details { get; set; }
    }

}
