using AssetManagement.DTOs.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.Services.Interfaces
{
    public interface IRequestService
    {
        Task RequestAssetAsync(string assetCode, int userId);
        Task<List<AssetRequestDto>> GetPendingRequestsAsync();
        Task ApproveRequestAsync(int requestId);
        Task RejectRequestAsync(int requestId);
        Task<IEnumerable<AssetRequestDto>> GetRequestsByUserAsync(int userId);
    }
}
