using ECommerceCompanyDataAccessLayer.Enums;
using System.ComponentModel.DataAnnotations;

namespace ECommerceCompanyDataAccessLayer.Models
{
    public class Product
    {
        [Key] 
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [StringLength(50, ErrorMessage = "Product name cannot exceed 50 characters")]
        [RegularExpression(@"^[A-Za-z0-9 ]+$",
            ErrorMessage = "Product name can contain only alphabets, numbers and spaces")]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Price cannot be less than 0")]
        public decimal Price { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a category")]
        public ProductCategory Category { get; set; }
    }
}
