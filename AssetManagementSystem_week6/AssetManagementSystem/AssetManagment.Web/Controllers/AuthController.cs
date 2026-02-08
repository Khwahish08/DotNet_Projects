using AssetManagement.DTOs.Auth;
using Microsoft.AspNetCore.Mvc;

public class AuthController : Controller
{
    private readonly IHttpClientFactory _clientFactory;

    public AuthController(IHttpClientFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var client = _clientFactory.CreateClient("AssetAPI");

        var response = await client.PostAsJsonAsync("api/auth/login", dto);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Invalid login");
            return View(dto);
        }

        var result = await response.Content.ReadFromJsonAsync<LoginResultDto>();

        HttpContext.Session.SetString("JWT", result!.Token);
        HttpContext.Session.SetString("Role", result.Role.ToString());

        return RedirectToAction("Index", "Asset");
    }


    [HttpGet]
    public IActionResult Signup()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Signup(SignupDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var client = _clientFactory.CreateClient("AssetAPI");

        var response = await client.PostAsJsonAsync("api/auth/signup", dto);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "User already exists");
            return View(dto);
        }

        TempData["Success"] = "Signup successful. Please login.";
        return RedirectToAction("Login");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
