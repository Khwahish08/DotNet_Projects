using AssetManagement.Models.Enums;

namespace AssetManagement.DTOs.Requests
{
    public class AssetRequestDto
    {
        public int RequestId { get; set; }
        public string AssetCode { get; set; } = string.Empty;
        public string AssetName { get; set; } = string.Empty;
        public AssetType AssetType { get; set; }
        public bool Assigned { get; set; }
        public string? AssignedToUserName { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public RequestStatus RequestStatus { get; set; }
    }
}
