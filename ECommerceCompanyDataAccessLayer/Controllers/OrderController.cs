using ECommerceCompanyDataAccessLayer.DataTransferObjects;
using ECommerceCompanyDataAccessLayer.Models;
using ECommerceCompanyDataAccessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
        public IActionResult AddItem(int productId, int quantity)
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            int? orderId = HttpContext.Session.GetInt32("OrderId");

            if (orderId == null || orderId == 0)
            {
                orderId = _orderService.CreateOrder(username);
                HttpContext.Session.SetInt32("OrderId", orderId.Value);
            }

            _orderService.AddItem(orderId.Value, productId, quantity);

            TempData["Message"] = "Added to cart";
            return RedirectToAction("ViewAllProducts", "Product");
        }

        public IActionResult ViewCart()
        {
            var orderId = HttpContext.Session.GetInt32("OrderId");

            if (orderId == null)
            {
                ViewBag.Message = "Your cart is empty.";
                return View("Summary", new List<OrderSummaryItem>());
            }

            var items = _orderService.GetOrderSummary(orderId.Value);
            ViewBag.Total = items.Sum(i => i.Subtotal);
            ViewBag.OrderId = orderId;

            return View("Summary", items);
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
            bool confirmed = _orderService.ConfirmOrder(orderId);

            if (confirmed)
            {
                HttpContext.Session.Remove("OrderId"); 
                TempData["SuccessMessage"] = "Order placed successfully!";
                return RedirectToAction("OrdersMenuForCustomer");
            }

            TempData["ErrorMessage"] = "Cart is empty.";
            return RedirectToAction("ViewCart");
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
