using ECommerceCompanyDataAccessLayer.Enums;

namespace ECommerceCompanyDataAccessLayer.DataTransferObjects
{
    public class CategorySalesReport
    {
        public ProductCategory Category { get; set; }
        public decimal TotalSales { get; set; }
    }
}
