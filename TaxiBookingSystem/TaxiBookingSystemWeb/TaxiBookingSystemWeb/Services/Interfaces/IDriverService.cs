using TaxiBookingSystemWeb.Models.ApiModels.Driver;
using TaxiBookingSystemWeb.Models.ApiModels.Ride;
using TaxiBookingSystemWeb.Models.ViewModels.Driver;
using TaxiBookingSystemWeb.Models.ViewModels.Ride;
using TaxiBookingSystemWeb.Models.ApiModels.Vehicle;

namespace TaxiBookingSystemWeb.Services.Interfaces
{
    public interface IDriverService
    {
        Task<DriverProfileApiModel?> GetProfileAsync(string token);

        Task RegisterVehicleAsync(string token, RegisterVehicleViewModel model);

        Task GoOnlineAsync(string token, UpdateLocationViewModel model);

        Task GoOfflineAsync(string token);

        Task UpdateLocationAsync(string token, UpdateLocationViewModel model);

        Task<List<RideDetailsApiModel>> GetDriverRidesAsync(string token);
        Task AcceptRideAsync(string token, Guid rideRequestId);
        Task RejectRideAsync(string token, Guid rideRequestId);
        Task<RideDetailsApiModel?> GetRideDetailsAsync(string token, Guid rideId);
        Task CancelRideAsync(string token, CancelRideViewModel model);
        Task CompleteRideAsync(string token, Guid rideId);
        Task StartRideAsync(string token, Guid rideId, string pin);
        Task<List<VehicleTypeApiModel>> GetVehicleTypesAsync(string token);
    }
}
