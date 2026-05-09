using AssetManagement.DTOs.Requests;
using AssetManagement.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AssetManagement.API.Controllers
{
    [ApiController]
    [Route("api/requests")]
    [Authorize]
    public class RequestController : ControllerBase
    {
        private readonly IAssetService _assetService;
        private readonly IRequestService _requestService;

        public RequestController(IAssetService assetService, IRequestService requestService)
        {
            _assetService = assetService;
            _requestService = requestService;
        }

        [Authorize(Roles = "Employee")]
        [HttpPost]
        public async Task<IActionResult> RequestAsset([FromBody] CreateAssetRequestDto dto)
        {
            await _requestService.RequestAssetAsync(dto.AssetCode, GetUserId());
            return Ok("Asset request submitted");
        }

        [Authorize(Roles = "Employee")]
        [HttpGet("my-requests")]
        public async Task<IActionResult> GetMyRequests()
        {
            var requests = await _requestService.GetRequestsByUserAsync(GetUserId());
            return Ok(requests);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingRequests()
        {
            var requests = await _requestService.GetPendingRequestsAsync();
            return Ok(requests);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{requestId}/approve")]
        public async Task<IActionResult> ApproveRequest(int requestId)
        {
            await _requestService.ApproveRequestAsync(requestId);
            return Ok("Request approved");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{requestId}/reject")]
        public async Task<IActionResult> RejectRequest(int requestId)
        {
            await _requestService.RejectRequestAsync(requestId);
            return Ok("Request rejected");
        }

        private int GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null) throw new UnauthorizedAccessException();
            return int.Parse(claim.Value);
        }
    }
}
