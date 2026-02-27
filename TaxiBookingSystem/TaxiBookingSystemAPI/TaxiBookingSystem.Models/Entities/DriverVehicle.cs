using System.ComponentModel.DataAnnotations.Schema;

namespace TaxiBookingSystem.Models.Entities
{
    public class DriverVehicle : BaseEntity
    {
        public Guid DriverId { get; set; }

        [ForeignKey(nameof(DriverId))]
        public Driver Driver { get; set; } = default!;

        public Guid VehicleTypeId { get; set; }

        [ForeignKey(nameof(VehicleTypeId))]
        public VehicleType VehicleType { get; set; } = default!;

        public string VehicleNumber { get; set; } = default!;
        public string VehicleModel { get; set; } = default!;
        public string Color { get; set; } = default!;

        public bool IsActive { get; set; } = true;
    }


}
