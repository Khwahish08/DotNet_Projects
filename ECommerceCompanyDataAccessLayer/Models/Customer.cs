using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceCompanyDataAccessLayer.Models
{
    public class Customer
    {
        [Key] 
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Customer name is required")]
        [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
        [RegularExpression(@"^[A-Za-z ]+$",
            ErrorMessage = "Name can contain only alphabets and spaces")]
        public string Name { get; set; }

        [Required(ErrorMessage = "City is required")]
        [StringLength(50, ErrorMessage = "City cannot exceed 50 characters")]
        [RegularExpression(@"^[A-Za-z ]+$",
            ErrorMessage = "City can contain only alphabets and spaces")]
        public string City { get; set; }

        [Required]
        [StringLength(50)]
        [ForeignKey("User")] 
        [RegularExpression(@"^[A-Za-z0-9._-]+$",
            ErrorMessage = "UserId can contain only letters, numbers, . - _")]
        public string Userid { get; set; }
    }
}
