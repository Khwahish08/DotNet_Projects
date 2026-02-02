using ECommerceCompanyDataAccessLayer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ECommerceCompanyDataAccessLayer.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }
        private IActionResult IsUser()
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            return null;
        }

        public IActionResult CustomersMenu()
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            if (!IsAdmin()) 
                return Unauthorized();
            return View();
        }

        public IActionResult ViewAllCustomers()
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            if (!IsAdmin()) 
                return Unauthorized();

            var customers = _customerService.GetAllCustomers();
            return View(customers);
        }

        public IActionResult ViewCustomer()
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            if (!IsAdmin()) return Unauthorized();

            return View();
        }

        [HttpPost]
        public IActionResult ViewCustomer(int customerId)
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            if (!IsAdmin()) return Unauthorized();

            return RedirectToAction("ViewCustomerDetails", new { id = customerId });
        }

        public IActionResult ViewCustomerDetails(int id)
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            if (!IsAdmin()) return Unauthorized();

            var customer = _customerService.GetCustomerById(id);

            if (customer == null)
            {
                ViewBag.ErrorMessage = "Customer doesn't exist.";
                return View("CustomerNotFound");
            }

            return View(customer);
        }
    }
}
