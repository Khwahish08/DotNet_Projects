using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceCompanyDataAccessLayer.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        [ForeignKey("Customer")] 
        public int CustomerId { get; set; }

        [Required]
        public DateTime OrderDate { get; set; }

        [Required]
        [StringLength(50)]
        [RegularExpression(@"^[A-Za-z ]+$",
            ErrorMessage = "City can contain only alphabets and spaces")]
        public string ShippingCity { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Total amount cannot be less than 0")]
        public decimal TotalAmount { get; set; }

        public Customer Customer { get; set; }
    }
}
