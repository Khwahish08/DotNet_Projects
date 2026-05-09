using System.ComponentModel.DataAnnotations;

namespace AssetManagement.Models.Entities
{
    public class RequestStatus : BaseEntity
    {
        [Key]
        public int RequestStatusId {get; set;}

        public string RequestStatusName {get; set;}

        public ICollection<AssetRequest> AssetRequests { get; set; }
    }
}
