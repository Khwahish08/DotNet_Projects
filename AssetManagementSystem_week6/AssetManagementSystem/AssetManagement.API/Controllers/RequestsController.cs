using AssetManagement.DTOs.Requests;
using AssetManagement.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagement.API.Controllers
{
    [ApiController]
    [Route("api/requests")]
    [Authorize]
    public class RequestsController : ControllerBase
    {
        private readonly IRequestService _requestService;

        public RequestsController(IRequestService requestService)
        {
            _requestService = requestService;
        }

        [Authorize(Roles = "Employee")]
        [HttpPost]
        public async Task<IActionResult> CreateRequest(CreateAssetRequestDto dto)
        {
            var requestNumber = await _requestService.CreateRequestAsync(dto);
            return Ok(new { RequestNumber = requestNumber });
        }

        [Authorize(Roles = "Employee")]
        [HttpGet("userRequests")]
        public async Task<IActionResult> GetMyRequests()
        {
            var result = await _requestService.GetMyRequestsAsync();
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("approve/{requestNumber}")]
        public async Task<IActionResult> Approve(string requestNumber)
        {
            await _requestService.ApproveRequestAsync(requestNumber);
            return Ok("Request Approved");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("reject/{requestNumber}")]
        public async Task<IActionResult> Reject(string requestNumber)
        {
            await _requestService.RejectRequestAsync(requestNumber);
            return Ok("Request Rejected");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllRequests()
        {
            var result = await _requestService.GetAllRequestsAsync();
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingRequests()
        {
            var result = await _requestService.GetPendingRequestsAsync();
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("approved")]
        public async Task<IActionResult> GetApprovedRequests()
        {
            var result = await _requestService.GetApprovedRequestsAsync();
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("unassign/{requestNumber}")]
        public async Task<IActionResult> Unassign(string requestNumber)
        {
            await _requestService.UnassignAssetAsync(requestNumber);
            return Ok("Asset Returned Successfully");
        }

        [Authorize(Roles = "Employee")]
        [HttpPut("cancel/{requestNumber}")]
        public async Task<IActionResult> Cancel(string requestNumber)
        {
            await _requestService.CancelRequestAsync(requestNumber);
            return Ok("Request Cancelled Successfully");
        }
    }
}
