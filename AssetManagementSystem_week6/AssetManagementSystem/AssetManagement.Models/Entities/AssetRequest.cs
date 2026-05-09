using AssetManagement.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.Models.Entities
{
    public class AssetRequest
    {
        [Key]
        public int AssetRequestId { get; set; }

        [ForeignKey("Asset")]
        public int AssetId { get; set; }
        public Asset Asset { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; }

        public DateTime RequestedOn { get; set; } = DateTime.UtcNow;

        public RequestStatus Status { get; set; }
    }
}
