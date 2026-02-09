using AssetManagement.DTOs.Requests;

namespace AssetManagment.Web.Services.Interfaces
{
    public interface IRequestApiService
    {
        Task RequestAssetAsync(CreateAssetRequestDto dto, string jwtToken);
        Task<List<AssetRequestDto>> GetPendingRequestsAsync(string jwtToken);
        Task ApproveRequestAsync(int requestId, string jwtToken);
        Task RejectRequestAsync(int requestId, string jwtToken);
        Task<IEnumerable<AssetRequestDto>> GetMyRequestsAsync(string jwtToken);
    }
}
