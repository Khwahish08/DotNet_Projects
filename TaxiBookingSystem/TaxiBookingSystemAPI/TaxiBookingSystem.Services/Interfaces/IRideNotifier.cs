using TaxiBookingSystem.DTOs.RideRequest;

namespace TaxiBookingSystem.Services.Interfaces
{
    public interface IRideNotifier
    {
        Task SendRideRequestAsync(Guid driverUserId, RideRequestNotificationDto payload);
    }
}
