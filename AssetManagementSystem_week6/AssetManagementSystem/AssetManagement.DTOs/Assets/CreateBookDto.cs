using AssetManagement.DTOs.Validations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Assets
{
    public class CreateBookDto : CreateAssetBaseDto
    {
        [Required(ErrorMessage = "Author name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Author name must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Only letters are allowed")]
        public string Author { get; set; }

        [Required(ErrorMessage = "Publish date is required")]
        [PastDate(ErrorMessage = "Publish date must be in the past")]
        [DataType(DataType.Date)]
        public DateTime PublishDate { get; set; } = DateTime.Today;
    }
}
