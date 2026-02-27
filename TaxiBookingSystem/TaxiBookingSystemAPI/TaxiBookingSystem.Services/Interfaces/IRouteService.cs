namespace TaxiBookingSystem.Services.Interfaces
{
    public interface IRouteService
    {
        Task<double> GetDistanceAsync(
            double pickupLat,
            double pickupLng,
            double dropLat,
            double dropLng);
    }
}
