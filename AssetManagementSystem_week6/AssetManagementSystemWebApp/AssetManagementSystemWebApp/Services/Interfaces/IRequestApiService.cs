using AssetManagementSystemWebApp.ViewModels.Requests;

namespace AssetManagementSystemWebApp.Services.Interfaces
{
    public interface IRequestApiService
    {
        Task<string?> CreateRequestAsync(CreateRequestViewModel model);
        Task<List<AssetRequestViewModel>> GetMyRequestsAsync();
        Task<List<AssetRequestViewModel>> GetAllRequestsAsync();
        Task<bool> ApproveAsync(string requestNumber);
        Task<bool> RejectAsync(string requestNumber);
        Task<bool> CancelAsync(string requestNumber);
        Task<bool> UnassignAsync(string requestNumber);
    }
}
