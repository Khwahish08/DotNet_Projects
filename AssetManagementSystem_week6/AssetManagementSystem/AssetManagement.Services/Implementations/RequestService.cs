using AssetManagement.Data.Repositories.Interfaces;
using AssetManagement.DTOs.Requests;
using AssetManagement.Models.Entities;
using AssetManagement.Models.Enums;
using AssetManagement.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AssetManagement.Services.Implementations
{
        public class RequestService : IRequestService
        {
            private readonly IAssetRequestRepository _requestRepo;
            private readonly IAssetRepository _assetRepository;
            private readonly IAssetService _assetService; 

            public RequestService(IAssetRequestRepository requestRepo, IAssetService assetService, IAssetRepository assetRepository)
            {
                _requestRepo = requestRepo;
                _assetService = assetService;
                _assetRepository = assetRepository;
            }

            public async Task RequestAssetAsync(string assetCode, int userId)
            {
                var asset = await _assetRepository.GetByCodeAsync(assetCode);
                var request = new AssetRequest
                {
                    AssetId = asset.AssetId,
                    UserId = userId,
                    RequestedOn = DateTime.UtcNow,
                    Status = RequestStatus.Pending
                };

                await _requestRepo.AddAsync(request);
                await _requestRepo.SaveChangesAsync();
            }

            public async Task<List<AssetRequestDto>> GetPendingRequestsAsync()
            {
                var requests = await _requestRepo.GetPendingRequestsAsync();

            return requests.Select(r => new AssetRequestDto
            {
                RequestId = r.AssetRequestId,                 
                AssetCode = r.Asset.AssetCode,
                AssetName = r.Asset.AssetType switch
                {
                    AssetType.Book => r.Asset.Book!.Name,
                    AssetType.Hardware => r.Asset.Hardware!.Name,
                    AssetType.SoftwareLicense => r.Asset.SoftwareLicense!.Name,
                    _ => string.Empty
                },
                UserEmail = r.User.Email
            }).ToList();

        }

        public async Task ApproveRequestAsync(int requestId)
            {
                var request = await _requestRepo.GetByIdAsync(requestId, includeAsset: true);

                if (request == null)
                    throw new KeyNotFoundException("Request not found");

                if (request.Status != RequestStatus.Pending)
                    throw new InvalidOperationException("Request is not pending");

                if (request.Asset.IsAssigned)
                    throw new InvalidOperationException("Asset is already assigned");

                request.Status = RequestStatus.Approved;

                await _assetService.AssignAssetByCodeAsync(request.Asset.AssetCode, request.UserId);

                await _requestRepo.UpdateAsync(request);
            }

            public async Task RejectRequestAsync(int requestId)
            {
                var request = await _requestRepo.GetByIdAsync(requestId);

                if (request == null)
                    throw new KeyNotFoundException("Request not found");

                if (request.Status != RequestStatus.Pending)
                    throw new InvalidOperationException("Request is not pending");

                request.Status = RequestStatus.Rejected;
                await _requestRepo.UpdateAsync(request);
            }

        public async Task<IEnumerable<AssetRequestDto>> GetRequestsByUserAsync(int userId)
        {
            var requests = await _requestRepo.GetRequestsByUserAsync(userId);

            return requests.Select(r => new AssetRequestDto
            {
                RequestId = r.AssetRequestId,
                AssetCode = r.Asset.AssetCode,
                AssetType = r.Asset.AssetType,
                Assigned = r.Asset.IsAssigned,
                AssignedToUserName = r.Asset.AssignedToUser?.FullName,
                AssetName = r.Asset.AssetType switch
                {
                    AssetType.Book => r.Asset.Book?.Name,
                    AssetType.Hardware => r.Asset.Hardware?.Name,
                    AssetType.SoftwareLicense => r.Asset.SoftwareLicense?.Name,
                    _ => null
                },
                RequestStatus = r.Status,
                UserEmail = r.User.Email
            });
        }
    }

}
