using TaxiBookingSystemWeb.Models.ApiModels.Driver;
using TaxiBookingSystemWeb.Models.ApiModels.Ride;

namespace TaxiBookingSystemWeb.Services.Interfaces
{
    public interface IAdminService
    {
        Task<List<RideDetailsApiModel>> GetAllRidesAsync(string token);
        Task<List<DriverDetailsApiModel>> GetPendingDriversAsync(string token);
        Task<List<DriverDetailsApiModel>> GetApprovedDriversAsync(string token);
        Task ApproveDriverAsync(Guid driverId, string token);
        Task RejectDriverAsync(Guid driverId, string token);
        Task DiscardDriverAsync(Guid driverId, string token);
    }
}
