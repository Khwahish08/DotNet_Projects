using System.ComponentModel.DataAnnotations;

namespace AssetManagement.DTOs.Requests
{
    public class AssetRequestResponseDto
    {
        public string RequestNumber { get; set; }
        public string AssetCode { get; set; }
        public string UserName { get; set; }
        public string Status { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime? IssueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
