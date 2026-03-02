using TaxiBookingSystem.DTOs.RideRequest;

namespace TaxiBookingSystem.Services.Interfaces
{
    public interface IRideNotifier
    {
        Task SendRideRequestAsync(Guid driverUserId, RideRequestNotificationDto payload);
        Task NotifyPassengerRideAcceptedAsync(Guid passengerUserId, Guid rideId);
        Task NotifyPassengerRideFailedAsync(Guid passengerUserId, Guid rideId);
        Task NotifyPassengerRideCancelledAsync(Guid passengerUserId, Guid rideId);
    }
}
