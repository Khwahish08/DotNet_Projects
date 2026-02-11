using AssetManagement.Models.Enums;
using AssetManagment.Web.Services.Interfaces;
using AssetManagment.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

public class AuthController : Controller
{
    private readonly IAuthApiService _authApiService;

    public AuthController(IAuthApiService authApiService)
    {
        _authApiService = authApiService;
    }

    [HttpGet]
    public IActionResult Signup()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Signup(SignupViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var success = await _authApiService.SignupAsync(model);

        if (!success)
        {
            ModelState.AddModelError("", "User already exists");
            return View(model);
        }

        TempData["Message"] = "Signup successful. Please login.";
        return RedirectToAction("Login");
    }


    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _authApiService.LoginAsync(model);

        if (result == null)
        {
            ModelState.AddModelError("", "Invalid email or password");
            TempData["Message"] = "Incorrect username or password.";
            return View(model);
        }

        HttpContext.Session.SetString("JWToken", result.Token);
        HttpContext.Session.SetString("UserRole", result.Role.ToString());

        return result.Role == UserRole.Admin
            ? RedirectToAction("IndexForAdmin", "Asset")
            : RedirectToAction("IndexForEmployee", "Asset");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
