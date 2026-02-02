using ECommerceCompanyDataAccessLayer.Data;
using ECommerceCompanyDataAccessLayer.Models;
using ECommerceCompanyDataAccessLayer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ECommerceCompanyDataAccessLayer.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        public IActionResult ProductMenuForCustomer()
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;
            return View();
        }

        public IActionResult ProductMenuForAdmin()
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;
            if (!IsAdmin())
                return Unauthorized();

            return View();
        }


        public IActionResult ViewAllProducts()
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;
            var products = _productService.GetAllProducts();
            return View(products);
        }

        public IActionResult ViewProductById()
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;
            return View();
        }

        [HttpPost]
        public IActionResult ViewProductById(int id)
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;
            return RedirectToAction("ViewProduct", new { id });
        }

        public IActionResult ViewProduct(int id)
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;
            var product = _productService.GetProductById(id);

            if (product == null)
            {
                ViewBag.Message = "Product not found.";
                return View();   
            }

            return View(product);
        }
        public IActionResult AddProduct()
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            if (!IsAdmin())
                return Unauthorized();

            return View();
        }

        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            if (!IsAdmin())
                return Unauthorized();

            if (!ModelState.IsValid)
                return View(product);

            _productService.AddProduct(product);

            TempData["SuccessMessage"] = "Product added successfully!";
            return RedirectToAction("AddProduct");
        }

        public IActionResult EditProduct(int id)
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            if (!IsAdmin()) return Unauthorized();

            var product = _productService.GetProductById(id);
            if (product == null) return NotFound();

            return View(product);
        }

        [HttpPost]
        public IActionResult EditProduct(Product product)
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            if (!IsAdmin()) 
                return Unauthorized();

            if (!ModelState.IsValid)
                return View(product);

            _productService.UpdateProduct(product);

            ViewBag.SuccessMessage = "Product edited successfully.";

            return View(product);
        }

        public IActionResult DeleteProduct(int id)
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            if (!IsAdmin())
                return Unauthorized();

            _productService.DeleteProduct(id);

            TempData["SuccessMessage"] = "Product deleted successfully.";

            return RedirectToAction("ProductMenuForAdmin");
        }


        private bool IsAdmin()
        {
            var role = HttpContext.Session.GetString("Role");
            return role == "Admin";
        }

        private IActionResult IsUser()
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            return null;
        }
    }
}

