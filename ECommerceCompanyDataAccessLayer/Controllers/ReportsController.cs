using ECommerceCompanyDataAccessLayer.Enums;
using ECommerceCompanyDataAccessLayer.Services;
using ECommerceCompanyDataAccessLayer.ViewModels;
using Microsoft.AspNetCore.Mvc;

public class ReportsController : Controller
{
    private readonly IReportService _reportService;
    private readonly IOrderService _orderService;
    private readonly IProductService _productService;
    private readonly ICustomerService _customerService; 

    public ReportsController(IReportService reportService, IOrderService orderService, IProductService productService, ICustomerService customerService)
    {
        _reportService = reportService;
        _orderService = orderService;
        _productService = productService;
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

    public IActionResult Index()
    {
        var redirect = IsUser();
        if (redirect != null) return redirect;

        if (!IsAdmin()) return Unauthorized();

        return View();
    }

    public IActionResult Sales(
    ProductCategory? category,
    int? productId,
    string city,
    DateTime? startDate,
    DateTime? endDate)
    {
        var model = new SalesDashboardViewModel
        {
            TotalSales = _reportService.GetTotalSales(),
            Categories = _productService.GetAllCategories(),
            Products = _productService.GetAllProducts(),
            Cities = _orderService.GetAllOrderCities(),
            StartDate = startDate,
            EndDate = endDate
        };

        if (category.HasValue)
        {
            model.SelectedCategory = category;
            model.CategorySales = _reportService.GetSalesByCategory(category.Value);
        }

        if (productId.HasValue)
        {
            model.SelectedProduct = productId;
            model.ProductSales = _reportService.GetSalesByProduct(productId.Value);
        }

        if (!string.IsNullOrEmpty(city))
        {
            model.SelectedCity = city;
            model.CitySales = _reportService.GetSalesByLocation(city);
        }

        if (startDate.HasValue && endDate.HasValue)
        {
            model.DateRangeSales =
                _reportService.GetSalesByDateRange(startDate.Value, endDate.Value);
        }

        return View(model);
    }

    public IActionResult ProductInsights()
    {
        var redirect = IsUser();
        if (redirect != null) return redirect;
        if (!IsAdmin()) return Unauthorized();

        var model = new ProductInsightsViewModel
        {
            MostPopularProducts = _reportService.GetMostPopularProducts(),
            TopSellingProducts = _reportService.GetTopSellingProducts(),
            TopProductPerCategory = _reportService.GetTopProductPerCategory()
        };

        return View(model);
    }

    public IActionResult CustomerInsights()
    {
        var redirect = IsUser();
        if (redirect != null) return redirect;
        if (!IsAdmin()) return Unauthorized();

        var model = new CustomerInsightsViewModel
        {
            TopCustomers = _reportService.GetTopCustomers(),
            CustomersByLocation = _customerService.GetCustomersByLocation()
        };

        return View(model);
    }
}
