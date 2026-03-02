namespace TaxiBookingSystemWeb.Services.Interfaces
{
    public interface IGeocodingService
    {
        Task<(decimal lat, decimal lng)> GetCoordinatesAsync(string address);
    }
}
