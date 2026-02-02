using ECommerceCompanyDataAccessLayer.Data;
using ECommerceCompanyDataAccessLayer.Models;
using ECommerceCompanyDataAccessLayer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceCompanyDataAccessLayer.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _accountService.Login(username, password);
            if (user == null)
            {
                ViewBag.Error = "Invalid username or password";
                return View();
            }

            HttpContext.Session.SetString("Username", user.Userid);
            HttpContext.Session.SetString("Role", user.Role);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Signup()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Signup(string name, string city, string username, string password)
        {
            var result = _accountService.Signup(name, city, username, password);

            if (!result)
            {
                ViewBag.Error = "User already exists!";
                return View();
            }

            ViewBag.Success = "Signup successful! Please login.";
            return RedirectToAction("Login");
        }

        public IActionResult Profile()
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login");

            var customer = _accountService.GetCustomerProfile(username);
            return View(customer);
        }

        [HttpPost]
        public IActionResult Profile(string name, string city)
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login");

            var updated = _accountService.UpdateCustomerProfile(username, name, city);

            if (!updated)
                return RedirectToAction("Login");

            ViewBag.Success = "Profile updated successfully!";
            var customer = _accountService.GetCustomerProfile(username);

            return View(customer);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

    }
}

