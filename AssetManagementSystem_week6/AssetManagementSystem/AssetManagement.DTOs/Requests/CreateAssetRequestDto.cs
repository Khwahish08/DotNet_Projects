using System.ComponentModel.DataAnnotations;

namespace AssetManagement.DTOs.Requests
{
    public class CreateAssetRequestDto
    {
        [Required]
        public string AssetCode { get; set; } = null!;
    }
}
