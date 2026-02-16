using AssetManagement.Data.UnitOfWork.Interfaces;
using AssetManagement.DTOs.Requests;
using AssetManagement.Models.Entities;
using AssetManagement.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AssetManagement.Services.Implementations
{
        public class RequestService : IRequestService
        {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public RequestService(
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<string> CreateRequestAsync(CreateAssetRequestDto dto)
        {
            var asset = await _unitOfWork.Assets
                .GetAll()
                .FirstOrDefaultAsync(a => a.AssetCode == dto.AssetCode && !a.IsDeleted);

            if (asset == null)
                throw new Exception("Asset not found");

            var userId = GetCurrentUserId();

            var requestNumber = GenerateRequestNumber(asset.AssetCode);

            var request = new AssetRequest
            {
                AssetId = asset.AssetId,
                UserId = userId,
                AssetRequestNumber = requestNumber,
                RequestStatusId = 3, 
            };

            await _unitOfWork.AssetRequests.AddAsync(request);
            await _unitOfWork.SaveChangesAsync();

            return requestNumber;
        }

        public async Task<IEnumerable<AssetRequestResponseDto>> GetMyRequestsAsync()
        {
            var userId = GetCurrentUserId();

            var requests = await _unitOfWork.AssetRequests
                .GetAll()
                .Include(r => r.Asset)
                .Include(r => r.RequestStatus)
                .Include(r => r.User)
                .Where(r => r.UserId == userId)
                .ToListAsync();

            return requests.Select(r => new AssetRequestResponseDto
            {
                RequestNumber = r.AssetRequestNumber,
                AssetCode = r.Asset.AssetCode,
                UserName = r.User.FullName,
                Status = r.RequestStatus.RequestStatusName,
                RequestDate = r.RequestDate,
                IssueDate = r.IssueDate,
                ReturnDate = r.ReturnDate
            });
        }

        public async Task ApproveRequestAsync(string requestNumber)
        {
            var request = await _unitOfWork.AssetRequests
                .GetAll()
                .Include(r => r.Asset)
                .FirstOrDefaultAsync(r => r.AssetRequestNumber == requestNumber);

            if (request == null)
                throw new Exception("Request not found");

            if (request.RequestStatusId != 3)
                throw new Exception("Only pending requests can be approved");

            if (request.Asset.IsAssigned)
                throw new Exception("Asset is already assigned");

            var issueDate = DateTime.UtcNow;

            request.RequestStatusId = 1; 
            request.IssueDate = issueDate;
            request.ReturnDate = issueDate.AddDays(7);

            request.Asset.IsAssigned = true; 

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task RejectRequestAsync(string requestNumber)
        {
            var request =  await _unitOfWork.AssetRequests
                .GetAll()
                .FirstOrDefaultAsync(r => r.AssetRequestNumber == requestNumber);

            if (request == null)
                throw new Exception("Request not found");

            request.RequestStatusId = 2;

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UnassignAssetAsync(string requestNumber)
        {
            var request = await _unitOfWork.AssetRequests
                .GetAll()
                .Include(r => r.Asset)
                .FirstOrDefaultAsync(r => r.AssetRequestNumber == requestNumber);

            if (request == null)
                throw new Exception("Request not found");

            if (request.RequestStatusId != 1) 
                throw new Exception("Only approved requests can be returned");

            request.RequestStatusId = 5; 

            request.Asset.IsAssigned = false;

            request.ReturnDate = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<AssetRequestResponseDto>> GetAllRequestsAsync()
        {
            var requests = await _unitOfWork.AssetRequests
                .GetAll()
                .Include(r => r.Asset)
                .Include(r => r.User)
                .Include(r => r.RequestStatus)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            return requests.Select(r => new AssetRequestResponseDto
            {
                RequestNumber = r.AssetRequestNumber,
                AssetCode = r.Asset.AssetCode,
                UserName = r.User.FullName,
                Status = r.RequestStatus.RequestStatusName,
                RequestDate = r.RequestDate,
                IssueDate = r.IssueDate,
                ReturnDate = r.ReturnDate
            });
        }

        public async Task<IEnumerable<AssetRequestResponseDto>> GetPendingRequestsAsync()
        {
            var requests = await _unitOfWork.AssetRequests
                .GetAll()
                .Include(r => r.Asset)
                .Include(r => r.User)
                .Include(r => r.RequestStatus)
                .Where(r => r.RequestStatus.RequestStatusName == "Pending")
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            return requests.Select(r => new AssetRequestResponseDto
            {
                RequestNumber = r.AssetRequestNumber,
                AssetCode = r.Asset.AssetCode,
                UserName = r.User.FullName,
                Status = r.RequestStatus.RequestStatusName,
                RequestDate = r.RequestDate,
                IssueDate = r.IssueDate,
                ReturnDate = r.ReturnDate
            });
        }

        public async Task<IEnumerable<AssetRequestResponseDto>> GetApprovedRequestsAsync()
        {
            var requests = await _unitOfWork.AssetRequests
                .GetAll()
                .Include(r => r.Asset)
                .Include(r => r.User)
                .Include(r => r.RequestStatus)
                .Where(r => r.RequestStatusId == 1) 
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            return requests.Select(r => new AssetRequestResponseDto
            {
                RequestNumber = r.AssetRequestNumber,
                AssetCode = r.Asset.AssetCode,
                UserName = r.User.FullName,
                Status = r.RequestStatus.RequestStatusName,
                RequestDate = r.RequestDate,
                IssueDate = r.IssueDate,
                ReturnDate = r.ReturnDate
            });
        }

        public async Task CancelRequestAsync(string requestNumber)
        {
            var request = await _unitOfWork.AssetRequests
                .GetAll()
                .Include(r => r.Asset)
                .FirstOrDefaultAsync(r => r.AssetRequestNumber == requestNumber);

            if (request == null)
                throw new Exception("Request not found");

            if (request.RequestStatusId != 3) 
                throw new Exception("Only pending requests can be cancelled");

            request.RequestStatusId = 4; 

            await _unitOfWork.SaveChangesAsync();
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor?
                .HttpContext?
                .User?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return int.Parse(userIdClaim);
        }

        private string GenerateRequestNumber(string assetCode)
        {
            var email = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Email)?.Value;

            var date = DateTime.Now;

            return $"RQ-{assetCode}-{email}-{date:dd/MM/yy-H-m}";
        }
    }

}
