using Microsoft.AspNetCore.Mvc;
using TaxiBookingSystemWeb.Models.ViewModels.Auth;
using TaxiBookingSystemWeb.Models.ApiModels.Auth;
using TaxiBookingSystemWeb.Services.Interfaces;

namespace TaxiBookingSystemWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            var result = await _authService.LoginAsync(model);

            if (result == null)
            {
                ModelState.AddModelError("", "Invalid credentials");
                return View(model);
            }

            HttpContext.Session.SetString("Role", result.Role);
            HttpContext.Session.SetString("Token", result.Token);
            HttpContext.Session.SetString("UserId", result.UserId.ToString()); 

            if (result.Role == "Passenger")
                return RedirectToAction("Dashboard", "Passenger");

            if (result.Role == "Driver")
                return RedirectToAction("SelectRole", "Driver");

            return RedirectToAction("RideHistory", "Admin");
        }

        public IActionResult Signup() => View();

        public IActionResult SignupPassenger() => View();

        public IActionResult SignupDriver() => View();

        [HttpPost]
        public async Task<IActionResult> SignupPassenger(RegisterUserViewModel model)
        {
            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("", "Passwords do not match");
                return View(model);
            }

            var success = await _authService.RegisterPassengerAsync(model);

            if (!success)
            {
                ModelState.AddModelError("", "Registration failed");
                return View(model);
            }

            return RedirectToAction("Login");
        }

        [HttpPost]
        public async Task<IActionResult> SignupDriver(RegisterUserViewModel model)
        {
            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("", "Passwords do not match");
                return View(model);
            }

            var success = await _authService.RegisterDriverAsync(model);

            if (!success)
            {
                ModelState.AddModelError("", "Registration failed");
                return View(model);
            }

            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            var role = HttpContext.Session.GetString("Role");
            var token = HttpContext.Session.GetString("Token");
            var UserId = HttpContext.Session.GetString("UserId");

            await _authService.LogoutAsync(role, token);

            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
