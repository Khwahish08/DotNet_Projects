using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetManagement.Models.Entities
{
    public class AssetRequest : BaseEntity
    {
        [Key]
        public int AssetRequestId { get; set; }

        public string AssetRequestNumber { get; set; }

        [ForeignKey("Asset")]
        public int AssetId { get; set; }
        public Asset Asset { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; }

        public DateTime RequestDate { get; set; } = DateTime.UtcNow;

        [ForeignKey("RequestStatus")]
        public int RequestStatusId { get; set; }

        public RequestStatus RequestStatus { get; set; }

        public DateTime? IssueDate { get; set; }
        public DateTime? ReturnDate {  get; set; }
    }
}
