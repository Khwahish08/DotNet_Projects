using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TaxiBookingSystemWeb.Models.ViewModels.Driver
{
    public class RegisterVehicleViewModel
    {
        public string LicenseNumber { get; set; } = default!;

        public string VehicleNumber { get; set; } = default!;

        public string VehicleModel { get; set; } = default!;

        public string Color { get; set; } = default!;

        public string VehicleTypeId { get; set; } = default!;

        public List<SelectListItem>? VehicleTypes { get; set; }
    }
}
