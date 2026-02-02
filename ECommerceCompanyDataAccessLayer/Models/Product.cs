using ECommerceCompanyDataAccessLayer.Enums;
using System.ComponentModel.DataAnnotations;

namespace ECommerceCompanyDataAccessLayer.Models
{
    public class Product
    {
        public int ProductId {  get; set; }

        public string ProductName { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(1, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a category")]
        public ProductCategory Category { get; set; }
    }
}
