using ECommerceCompanyDataAccessLayer.Enums;

namespace ECommerceCompanyDataAccessLayer.Data
{
    public class CategorySalesReport
    {
        public ProductCategory Category { get; set; }
        public decimal TotalSales { get; set; }
    }
}
