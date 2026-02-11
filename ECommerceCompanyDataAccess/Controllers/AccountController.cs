using Microsoft.AspNetCore.Mvc;

namespace ECommerceCompanyDataAccess.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
    }
}
