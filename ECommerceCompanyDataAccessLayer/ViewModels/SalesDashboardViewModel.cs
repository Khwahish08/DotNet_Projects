using ECommerceCompanyDataAccessLayer.DataTransferObjects;
using ECommerceCompanyDataAccessLayer.Models;
using ECommerceCompanyDataAccessLayer.Enums;

namespace ECommerceCompanyDataAccessLayer.ViewModels
{
    public class SalesDashboardViewModel
    {
        public decimal TotalSales { get; set; }

        public ProductCategory? SelectedCategory { get; set; }
        public decimal? CategorySales { get; set; }
        public List<ProductCategory> Categories { get; set; }


        public List<Product> Products { get; set; }
        public int? SelectedProduct { get; set; }
        public decimal? ProductSales { get; set; }

        public List<string> Cities { get; set; }
        public string? SelectedCity { get; set; }
        public decimal? CitySales { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? DateRangeSales { get; set; }
    }


}
