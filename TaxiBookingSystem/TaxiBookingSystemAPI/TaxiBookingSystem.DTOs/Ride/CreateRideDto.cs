using System.ComponentModel.DataAnnotations;

namespace TaxiBookingSystem.DTOs.Ride
{
    public class CreateRideDto
    {
        [Required(ErrorMessage = "Pickup location is required.")]
        [MaxLength(200, ErrorMessage = "Pickup location cannot exceed 200 characters.")]
        public string PickupLocation { get; set; } = default!;

        [Required(ErrorMessage = "Drop location is required.")]
        [MaxLength(200, ErrorMessage = "Drop location cannot exceed 200 characters.")]
        public string DropLocation { get; set; } = default!;

        [Required(ErrorMessage = "Pickup latitude is required.")]
        [Range(-90, 90, ErrorMessage = "Pickup latitude must be between -90 and 90.")]
        public decimal PickupLatitude { get; set; }

        [Required(ErrorMessage = "Pickup longitude is required.")]
        [Range(-180, 180, ErrorMessage = "Pickup longitude must be between -180 and 180.")]
        public decimal PickupLongitude { get; set; }

        [Required(ErrorMessage = "Drop latitude is required.")]
        [Range(-90, 90, ErrorMessage = "Drop latitude must be between -90 and 90.")]
        public decimal DropLatitude { get; set; }

        [Required(ErrorMessage = "Drop longitude is required.")]
        [Range(-180, 180, ErrorMessage = "Drop longitude must be between -180 and 180.")]
        public decimal DropLongitude { get; set; }

        [Required(ErrorMessage = "Vehicle type Id is required.")]
        public Guid VehicleTypeId { get; set; } = default!;
    }
}
