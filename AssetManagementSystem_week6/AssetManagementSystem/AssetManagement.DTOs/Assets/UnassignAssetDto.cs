using System.ComponentModel.DataAnnotations;

namespace AssetManagement.DTOs.Assets
{
    public class UnassignAssetDto
    {
        [Required]
        public string AssetCode { get; set; }
    }
}
