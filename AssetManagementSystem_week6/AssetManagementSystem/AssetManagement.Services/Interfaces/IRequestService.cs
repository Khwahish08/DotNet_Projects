using AssetManagement.DTOs.Requests;

namespace AssetManagement.Services.Interfaces
{
    public interface IRequestService
    {
        Task<string> CreateRequestAsync(CreateAssetRequestDto dto);
        Task<IEnumerable<AssetRequestResponseDto>> GetMyRequestsAsync();
        Task ApproveRequestAsync(string requestNumber);
        Task RejectRequestAsync(string requestNumber);
        Task<IEnumerable<AssetRequestResponseDto>> GetAllRequestsAsync();
        Task<IEnumerable<AssetRequestResponseDto>> GetPendingRequestsAsync();
        Task<IEnumerable<AssetRequestResponseDto>> GetApprovedRequestsAsync();
        Task UnassignAssetAsync(string requestNumber);
        Task CancelRequestAsync(string requestNumber);
    }
}
