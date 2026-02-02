using ECommerceCompanyDataAccessLayer.Services;
using Microsoft.AspNetCore.Mvc;

public class ReportsController : Controller
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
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

    public IActionResult TotalSales()
    {
        var redirect = IsUser();
        if (redirect != null) return redirect;

        if (!IsAdmin()) return Unauthorized();

        var totalSales = _reportService.GetTotalSales();
        return View(totalSales);
    }

    public IActionResult PopularProduct()
    {
        var redirect = IsUser();
        if (redirect != null) return redirect;

        if (!IsAdmin()) return Unauthorized();

        var product = _reportService.GetMostPopularProduct();
        return View(product);
    }

    public IActionResult TopCustomers()
    {
        var redirect = IsUser();
        if (redirect != null) return redirect;

        if (!IsAdmin()) return Unauthorized();

        var customers = _reportService.GetTopCustomers();
        return View(customers);
    }

    public IActionResult SalesByDate()
    {
        var redirect = IsUser();
        if (redirect != null) return redirect;

        if (!IsAdmin()) return Unauthorized();

        return View();
    }

    [HttpPost]
    public IActionResult SalesByDate(DateTime startDate, DateTime endDate)
    {
        var redirect = IsUser();
        if (redirect != null) return redirect;

        if (!IsAdmin()) return Unauthorized();

        var result = _reportService.GetSalesByDateRange(startDate, endDate);
        return View("SalesByDateResult", result);
    }

    public IActionResult OrdersByLocation()
    {
        var redirect = IsUser();
        if (redirect != null) return redirect;

        if (!IsAdmin()) return Unauthorized();

        var orders = _reportService.GetOrdersSortedByLocation();
        return View(orders);
    }

    public IActionResult OrdersByCategory()
    {
        var redirect = IsUser();
        if (redirect != null) return redirect;

        if (!IsAdmin()) return Unauthorized();

        var report = _reportService.GetOrdersByCategory();
        return View(report);
    }
}
