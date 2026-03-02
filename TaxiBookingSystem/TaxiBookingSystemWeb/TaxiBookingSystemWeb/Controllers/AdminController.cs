using Microsoft.AspNetCore.Mvc;
using TaxiBookingSystemWeb.Services.Interfaces;

namespace TaxiBookingSystemWeb.Controllers
{
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        private string GetToken()
        {
            return HttpContext.Session.GetString("Token")!;
        }

        public IActionResult Index() => View();

        public async Task<IActionResult> RideHistory()
        {
            var rides = await _adminService.GetAllRidesAsync(GetToken());
            return View(rides);
        }

        public async Task<IActionResult> PendingDrivers()
        {
            var drivers = await _adminService.GetPendingDriversAsync(GetToken());
            return View(drivers);
        }

        public async Task<IActionResult> ApprovedDrivers()
        {
            var drivers = await _adminService.GetApprovedDriversAsync(GetToken());
            return View(drivers);
        }

        public async Task<IActionResult> Approve(Guid id)
        {
            try
            {
                await _adminService.ApproveDriverAsync(id, GetToken());
                ViewBag.Message = "Driver approved successfully.";
            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;
            }

            return RedirectToAction("PendingDrivers");
        }

        public async Task<IActionResult> Reject(Guid id)
        {
            await _adminService.RejectDriverAsync(id, GetToken());
            return RedirectToAction("PendingDrivers");
        }

        public async Task<IActionResult> Discard(Guid id)
        {
            await _adminService.DiscardDriverAsync(id, GetToken());
            return RedirectToAction("ApprovedDrivers");
        }
    }
}