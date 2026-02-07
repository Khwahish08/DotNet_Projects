using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.Models.Entities
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Book name is required")]
        [StringLength(150, ErrorMessage = "Book name cannot exceed 150 characters")]
        [RegularExpression(
            @"^[A-Za-z0-9\s.,'-]+$",
            ErrorMessage = "Book name contains invalid characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Author name is required")]
        [StringLength(100, ErrorMessage = "Author name cannot exceed 100 characters")]
        [RegularExpression(
            @"^[A-Za-z\s]+$",
            ErrorMessage = "Author name must contain only alphabets")]
        public string Author { get; set; }

        [Required]
        [PastDate(ErrorMessage = "Publish date must be in the past")]
        public DateTime PublishDate { get; set; }


        [ForeignKey("Asset")]
        public int AssetId { get; set; }

        public Asset Asset { get; set; }
    }
}
