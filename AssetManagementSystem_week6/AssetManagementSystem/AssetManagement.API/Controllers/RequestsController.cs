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
    public class RequestsController : ControllerBase
    {
        private readonly IRequestService _requestService;
        private readonly ILogger<RequestsController> _logger;

        public RequestsController(IRequestService requestService, ILogger<RequestsController> logger)
        {
            _requestService = requestService;
            _logger = logger;
        }

        [Authorize(Roles = "Employee")]
        [HttpPost]
        public async Task<IActionResult> CreateRequest(CreateAssetRequestDto dto)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value ?? "UnknownUser";

            _logger.LogInformation(
                "User {Email} attempting to create request for AssetCode {AssetCode}",
                email,
                dto.AssetCode);

            try
            {
                var requestNumber = await _requestService.CreateRequestAsync(dto);

                _logger.LogInformation(
                    "Request {RequestNumber} created successfully by {Email}",
                    requestNumber,
                    email);

                return Ok(new { RequestNumber = requestNumber });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "Request creation failed for AssetCode {AssetCode} by {Email}",
                    dto.AssetCode,
                    email);

                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Employee")]
        [HttpGet("userRequests")]
        public async Task<IActionResult> GetMyRequests()
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value ?? "UnknownUser";

            _logger.LogInformation(
                "User {Email} requesting their asset requests",
                email);

            try
            {
                var result = await _requestService.GetMyRequestsAsync();

                _logger.LogInformation(
                    "User {Email} retrieved their requests successfully",
                    email);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "Failed to retrieve requests for {Email}",
                    email);

                return BadRequest(ex.Message);
            }
        }


        [Authorize(Roles = "Admin")]
        [HttpPut("approve/{requestNumber}")]
        public async Task<IActionResult> Approve(string requestNumber)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value ?? "UnknownUser";

            _logger.LogInformation(
                "Admin {Email} attempting to approve request {RequestNumber}",
                email,
                requestNumber);

            try
            {
                await _requestService.ApproveRequestAsync(requestNumber);

                _logger.LogInformation(
                    "Request {RequestNumber} approved by {Email}",
                    requestNumber,
                    email);

                return Ok("Request Approved");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "Approval failed for {RequestNumber} by {Email}",
                    requestNumber,
                    email);

                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("reject/{requestNumber}")]
        public async Task<IActionResult> Reject(string requestNumber)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value ?? "UnknownUser";

            _logger.LogInformation(
                "Admin {Email} attempting to reject request {RequestNumber}",
                email,
                requestNumber);

            try
            {
                await _requestService.RejectRequestAsync(requestNumber);

                _logger.LogInformation(
                    "Request {RequestNumber} rejected by {Email}",
                    requestNumber,
                    email);

                return Ok("Request Rejected");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "Rejection failed for {RequestNumber} by {Email}",
                    requestNumber,
                    email);

                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllRequests()
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value ?? "UnknownUser";

            _logger.LogInformation(
                "Admin {Email} requesting all asset requests",
                email);

            try
            {
                var result = await _requestService.GetAllRequestsAsync();

                _logger.LogInformation(
                    "Admin {Email} retrieved all requests successfully",
                    email);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "Failed to retrieve all requests for admin {Email}",
                    email);

                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingRequests()
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value ?? "UnknownUser";

            _logger.LogInformation(
                "Admin {Email} requesting pending requests",
                email);

            try
            {
                var result = await _requestService.GetPendingRequestsAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "Failed to retrieve pending requests for {Email}",
                    email);

                return BadRequest(ex.Message);
            }
        }


        [Authorize(Roles = "Admin")]
        [HttpGet("approved")]
        public async Task<IActionResult> GetApprovedRequests()
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value ?? "UnknownUser";

            _logger.LogInformation(
                "Admin {Email} requesting approved requests",
                email);

            try
            {
                var result = await _requestService.GetApprovedRequestsAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "Failed to retrieve approved requests for {Email}",
                    email);

                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("unassign/{requestNumber}")]
        public async Task<IActionResult> Unassign(string requestNumber)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value ?? "UnknownUser";

            _logger.LogInformation(
                "Admin {Email} attempting to unassign request {RequestNumber}",
                email,
                requestNumber);

            try
            {
                await _requestService.UnassignAssetAsync(requestNumber);

                _logger.LogInformation(
                    "Request {RequestNumber} unassigned successfully by {Email}",
                    requestNumber,
                    email);

                return Ok("Asset Returned Successfully");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "Unassign failed for {RequestNumber} by {Email}",
                    requestNumber,
                    email);

                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Employee")]
        [HttpPut("cancel/{requestNumber}")]
        public async Task<IActionResult> Cancel(string requestNumber)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value ?? "UnknownUser";

            _logger.LogInformation(
                "User {Email} attempting to cancel request {RequestNumber}",
                email,
                requestNumber);

            try
            {
                await _requestService.CancelRequestAsync(requestNumber);

                _logger.LogInformation(
                    "Request {RequestNumber} cancelled successfully by {Email}",
                    requestNumber,
                    email);

                return Ok("Request Cancelled Successfully");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "Cancellation failed for {RequestNumber} by {Email}",
                    requestNumber,
                    email);

                return BadRequest(ex.Message);
            }
        }
    }
}
