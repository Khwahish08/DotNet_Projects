using AssetManagementSystemWebApp.Services.Interfaces;
using AssetManagementSystemWebApp.ViewModels.Requests;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagement.Controllers
{
    public class RequestController : Controller
    {
        private readonly IRequestApiService _requestService;

        public RequestController(IRequestApiService requestService)
        {
            _requestService = requestService;
        }

        [HttpGet]
        public async Task<IActionResult> CreateRequest(string assetCode)
        {
            if (string.IsNullOrEmpty(assetCode))
                return BadRequest("AssetCode is required.");

            var model = new CreateRequestViewModel { AssetCode = assetCode };

            var result = await _requestService.CreateRequestAsync(model);

            if (result == null)
            {
                TempData["Error"] = "Request creation failed.";
            }
            else
            {
                TempData["Success"] = $"Request {result} created successfully.";
            }

            return RedirectToAction("GetAvailableAssets", "Assets");
        }


        [HttpGet]
        public async Task<IActionResult> GetEmployeeRequests()
        {
            var requests = await _requestService.GetMyRequestsAsync();
            return View(requests);
        }

        public async Task<IActionResult> Cancel(string requestNumber)
        {
            await _requestService.CancelAsync(requestNumber);
            return RedirectToAction("GetEmployeeRequests");
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRequests()
        {
            var requests = await _requestService.GetAllRequestsAsync();
            return View(requests);
        }

        public async Task<IActionResult> Approve(string requestNumber)
        {
            await _requestService.ApproveAsync(requestNumber);
            return RedirectToAction("GetAllRequests");
        }

        public async Task<IActionResult> Reject(string requestNumber)
        {
            await _requestService.RejectAsync(requestNumber);
            return RedirectToAction("GetAllRequests");
        }

        public async Task<IActionResult> Unassign(string requestNumber)
        {
            await _requestService.UnassignAsync(requestNumber);
            return RedirectToAction("GetAllRequests");
        }

    }
}
