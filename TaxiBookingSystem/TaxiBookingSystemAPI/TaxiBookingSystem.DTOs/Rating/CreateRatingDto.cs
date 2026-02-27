using System.ComponentModel.DataAnnotations;

namespace TaxiBookingSystem.DTOs.Rating
{
    public class CreateRatingDto
    {
        [Required(ErrorMessage = "RideId is required.")]
        public Guid RideId { get; set; }

        [Required(ErrorMessage = "Stars rating is required.")]
        [Range(1, 5, ErrorMessage = "Stars must be between 1 and 5.")]
        public int Stars { get; set; }

        [MaxLength(500, ErrorMessage = "Comment cannot exceed 500 characters.")]
        public string Comment { get; set; }
    }
}
