using ECommerceCompanyDataAccessLayer.DataTransferObjects;
using ECommerceCompanyDataAccessLayer.Enums;
using ECommerceCompanyDataAccessLayer.Models;

namespace ECommerceCompanyDataAccessLayer.Services
{
    public interface IReportService
    {
        decimal GetTotalSales();
        Product GetMostPopularProduct();
        List<TopCustomerReport> GetTopCustomers();
        decimal GetSalesByDateRange(DateTime start, DateTime end);

        decimal GetSalesByCategory(ProductCategory category);
        decimal GetSalesByProduct(int productId);
        decimal GetSalesByLocation(string city);
        public List<CategoryTopProductViewModel> GetTopProductPerCategory();
        public List<TopProductViewModel> GetTopSellingProducts();
        public List<PopularProductViewModel> GetMostPopularProducts();
    }

}
