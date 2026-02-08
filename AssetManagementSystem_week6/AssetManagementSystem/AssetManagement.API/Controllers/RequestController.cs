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

        public RequestController(IAssetService assetService)
        {
            _assetService = assetService;
        }

        // Employee requests an asset
        [Authorize(Roles = "Employee")]
        [HttpPost]
        public async Task<IActionResult> RequestAsset([FromBody] CreateAssetRequestDto dto)
        {
            await _assetService.RequestAssetAsync(dto.AssetCode, GetUserId());
            return Ok("Asset request submitted");
        }

        // Employee sees their own requests
        [Authorize(Roles = "Employee")]
        [HttpGet("my-requests")]
        public async Task<IActionResult> GetMyRequests()
        {
            var requests = await _assetService.GetAssetsByUserAsync(GetUserId());
            return Ok(requests);
        }

        // Admin sees all pending requests
        [Authorize(Roles = "Admin")]
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingRequests()
        {
            var requests = await _assetService.GetPendingRequestsAsync();
            return Ok(requests);
        }

        // Admin approves a request
        [Authorize(Roles = "Admin")]
        [HttpPut("{requestId}/approve")]
        public async Task<IActionResult> ApproveRequest(int requestId)
        {
            await _assetService.ApproveRequestAsync(requestId);
            return Ok("Request approved");
        }

        // Admin rejects a request
        [Authorize(Roles = "Admin")]
        [HttpPut("{requestId}/reject")]
        public async Task<IActionResult> RejectRequest(int requestId)
        {
            await _assetService.RejectRequestAsync(requestId);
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
