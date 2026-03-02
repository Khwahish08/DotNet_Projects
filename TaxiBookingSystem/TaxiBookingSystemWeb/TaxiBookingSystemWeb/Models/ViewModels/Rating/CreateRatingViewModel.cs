using System.ComponentModel.DataAnnotations;

namespace TaxiBookingSystemWeb.Models.ViewModels.Rating
{
    public class CreateRatingViewModel
    {
        public Guid RideId { get; set; }

        public int Stars { get; set; }

        public string Comment { get; set; }
    }
}
