namespace TaxiBookingSystem.Models.Entities
{
    public class VehicleType : BaseEntity
    {
        public string Name { get; set; } = default!;

        public decimal BaseFare { get; set; }
        public decimal PerKmRate { get; set; }
        public decimal PerMinuteRate { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<DriverVehicle> DriverVehicles { get; set; } = new List<DriverVehicle>();
    }
}
