using AssetManagement.DTOs.Assets;
using AssetManagement.DTOs.Requests;
using AssetManagment.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace AssetManagement.Controllers
{
    public class RequestController : Controller
    {
        private readonly IAssetApiService _assetApiService;
        private readonly IRequestApiService _requestApiService;

        public RequestController(IAssetApiService assetApiService, IRequestApiService requestApiService)
        {
            _assetApiService = assetApiService;
            _requestApiService = requestApiService;
        }

        [HttpPost]
        public async Task<IActionResult> RequestAsset(string assetCode)
        {
            var jwtToken = HttpContext.Session.GetString("JWToken");
            if (string.IsNullOrEmpty(jwtToken))
                return RedirectToAction("Login", "Account");

            var dto = new CreateAssetRequestDto { AssetCode = assetCode };

            try
            {
                await _requestApiService.RequestAssetAsync(dto, jwtToken);
                TempData["Success"] = "Asset request submitted successfully!";
            }
            catch (Exception exception)
            {
                TempData["Error"] = "Request failed: " + exception.Message;
            }

            return RedirectToAction("AvailableAssets","Asset");
        }

        public async Task<IActionResult> PendingRequests()
        {
            var jwtToken = HttpContext.Session.GetString("JWToken");
            if (string.IsNullOrEmpty(jwtToken))
                return RedirectToAction("Login", "Account");

            try
            {
                var pendingRequests = await _requestApiService.GetPendingRequestsAsync(jwtToken);
                return View(pendingRequests);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Failed to load pending requests: " + ex.Message;
                return View(new List<AssetRequestDto>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> ApproveRequest(int requestId)
        {
            var jwtToken = HttpContext.Session.GetString("JWToken");
            if (string.IsNullOrEmpty(jwtToken))
                return RedirectToAction("Login", "Account");

            try
            {
                await _requestApiService.ApproveRequestAsync(requestId, jwtToken);
                TempData["Success"] = "Request approved successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Failed to approve request: " + ex.Message;
            }

            return RedirectToAction("PendingRequests");
        }

        [HttpPost]
        public async Task<IActionResult> RejectRequest(int requestId)
        {
            var jwtToken = HttpContext.Session.GetString("JWToken");
            if (string.IsNullOrEmpty(jwtToken))
                return RedirectToAction("Login", "Account");

            try
            {
                await _requestApiService.RejectRequestAsync(requestId, jwtToken);
                TempData["Success"] = "Request rejected successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Failed to reject request: " + ex.Message;
            }

            return RedirectToAction("PendingRequests");
        }

        public async Task<IActionResult> MyRequests()
        {
            var jwtToken = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(jwtToken))
                return RedirectToAction("Login", "Account");

            try
            {
                var myRequests = await _requestApiService.GetMyRequestsAsync(jwtToken);

                return View(myRequests);
            }
            catch (HttpRequestException ex)
            {
                TempData["Error"] = "Failed to load your requests: " + ex.Message;
                return View(new List<AssetRequestDto>());
            }
        }


    }
}
