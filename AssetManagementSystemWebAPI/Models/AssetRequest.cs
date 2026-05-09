using AssetManagementSystemWebAPI.Enums;
using System.ComponentModel.DataAnnotations;

namespace AssetManagementSystemWebAPI.Models
{
    public class AssetRequest
    {
        [Key]
        public int AssetRequestId { get; set; }

        [Required]
        public int AssetId { get; set; }
        public Asset Asset { get; set; }

        [Required]
        public int UserId { get; set; }
        public User User { get; set; }

        public DateTime RequestedOn { get; set; } = DateTime.UtcNow;

        [Required]
        public RequestStatus Status { get; set; } 
    }


}
