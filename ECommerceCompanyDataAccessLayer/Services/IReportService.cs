using ECommerceCompanyDataAccessLayer.Models;
using ECommerceCompanyDataAccessLayer.Data;

namespace ECommerceCompanyDataAccessLayer.Services
{
    public interface IReportService
    {
        decimal GetTotalSales();
        Product GetMostPopularProduct();
        List<TopCustomerReport> GetTopCustomers();
        decimal GetSalesByDateRange(DateTime start, DateTime end);

        List<Order> GetOrdersSortedByLocation();
        List<CategorySalesReport> GetOrdersByCategory();
    }

}
