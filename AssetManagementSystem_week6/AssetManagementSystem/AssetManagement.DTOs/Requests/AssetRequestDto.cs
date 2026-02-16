using System.ComponentModel.DataAnnotations;

namespace AssetManagement.DTOs.Requests
{
    public class AssetRequestDto
    {
        [Required]
        public int AssetId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int RequestStatusId { get; set; }
    }
}
