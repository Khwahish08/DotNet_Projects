using TaxiBookingSystemWeb.Models.ApiModels.Ride;
using TaxiBookingSystemWeb.Models.ViewModels.Ride;

namespace TaxiBookingSystemWeb.Services.Interfaces
{
    public interface IPassengerService
    {
        Task<List<RideDetailsApiModel>> GetPassengerRidesAsync(string token);

        Task MarkRidePaidAsync(string token, Guid rideId);

        Task<List<EstimateFareResponseApiModel>> EstimateFareAsync(string token, BookRideViewModel model);

        Task<Guid> CreateRideAsync(string token, BookRideViewModel model, Guid vehicleTypeId);

        Task<RideDetailsApiModel?> GetRideDetailsAsync(string token,Guid rideId);

        Task CancelRideAsync(string token, CancelRideViewModel model);

        Task<List<CancellationReasonApiModel>> GetCancellationReasonsAsync(string token);

        Task<RideDetailsViewModel?> GetRideDetailsViewModelAsync(string token, Guid rideId);
        Task<RideDetailsApiModel?> GetActiveRideAsync(string token);

    }
}
