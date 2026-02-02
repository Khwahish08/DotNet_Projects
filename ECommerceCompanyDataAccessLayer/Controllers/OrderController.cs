using ECommerceCompanyDataAccessLayer.Models;
using ECommerceCompanyDataAccessLayer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ECommerceCompanyDataAccessLayer.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ICustomerService _customerService;
        private readonly IProductService _productService;

        public OrderController(IOrderService orderService, ICustomerService customerService, IProductService productService)
        {
            _orderService = orderService;
            _customerService = customerService;
            _productService = productService;
        }


        public IActionResult OrdersMenuForCustomer()
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            var role = HttpContext.Session.GetString("Role");
            if (role != "Customer")
                return Unauthorized();

            return View();
        }

        public IActionResult OrdersMenuForAdmin()
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            if (!IsAdmin())
                return Unauthorized();

            return View();
        }

        public IActionResult AddItems(int orderId)
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            ViewBag.OrderId = orderId;
            return View(_productService.GetAllProducts());
        }

        [HttpPost]
        public IActionResult AddItem(int orderId, int productId, int quantity)
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            if (quantity <= 0)
            {
                TempData["Message"] = "Please enter a valid quantity.";
                return RedirectToAction("AddItems", new { orderId });
            }

            if (orderId <= 0)
            {
                orderId = _orderService.CreateOrder(username);
            }

            _orderService.AddItem(orderId, productId, quantity);

            TempData["Message"] = "Product added to cart.";
            return RedirectToAction("AddItems", new { orderId });
        }

        public IActionResult Summary(int orderId)
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            var items = _orderService.GetOrderSummary(orderId);

            if (!items.Any())
            {
                ViewBag.Message = "Your cart is empty. Please add items first.";
                return View(items);
            }

            ViewBag.Total = items.Sum(item => item.Subtotal);
            ViewBag.OrderId = orderId;

            return View(items);
        }

        public IActionResult Confirm(int orderId)
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            bool confirmed = _orderService.ConfirmOrder(orderId);

            if (confirmed)
            {
                TempData["SuccessMessage"] = "Order confirmed successfully!";
                return RedirectToAction("OrdersMenuForCustomer");
            }

            TempData["ErrorMessage"] = "Cannot confirm an empty order. Please add items first.";
            return RedirectToAction("AddItems", new { orderId });
        }

        public IActionResult OrderHistory()
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var orders = _orderService.GetOrderHistory(username);
            if (orders == null || !orders.Any())
            {
                ViewBag.Info = "You have not placed any orders yet.";
            }

            return View(orders);
        }

        [HttpPost]
        public IActionResult RemoveItemFromCart(int orderId, int productId)
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            _orderService.RemoveItemFromCart(orderId, productId);
            return RedirectToAction("Summary", new { orderId });
        }

        public IActionResult ViewOrderDetails(int orderId, string returnUrl)
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            var items = _orderService.GetOrderSummary(orderId);

            ViewBag.Total = items.Sum(item => item.Subtotal);
            ViewBag.ReturnUrl = returnUrl;   

            return View(items);
        }

        public IActionResult ViewAllOrders()
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            if (!IsAdmin()) 
                return Unauthorized();
            return View(_orderService.GetAllOrders());
        }

        public IActionResult CustomerOrders()
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            if (!IsAdmin()) 
                return Unauthorized();
            return View();
        }

        [HttpPost]
        public IActionResult CustomerOrders(int customerId)
        {
            var redirect = IsUser();
            if (redirect != null) return redirect;

            if (!IsAdmin()) 
                return Unauthorized();

            var customer = _customerService.GetCustomerById(customerId);

            if (customerId <= 0)
            {
                ViewBag.Error = "Invalid customer id.";
                return View();
            }

            if (customer == null)
            {
                ViewBag.Error = "Customer does not exist.";
                return View();
            }

            var orders = _orderService.GetOrdersByCustomer(customerId);

            if (!orders.Any())
            {
                ViewBag.Info = "This customer has no orders.";
            }

            return View("CustomerOrdersResult", orders);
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
    }
}
