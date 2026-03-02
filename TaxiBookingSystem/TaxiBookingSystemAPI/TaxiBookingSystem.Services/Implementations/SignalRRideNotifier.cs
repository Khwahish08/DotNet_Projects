using Microsoft.AspNetCore.SignalR;
using TaxiBookingSystem.DTOs.RideRequest;
using TaxiBookingSystem.Helper;

namespace TaxiBookingSystem.Services.Implementations
{
    public class SignalRRideNotifier : IRideNotifier
    {
        private readonly IHubContext<RideHub> _hubContext;

        public SignalRRideNotifier(IHubContext<RideHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task SendRideRequestAsync(Guid driverUserId, RideRequestNotificationDto payload)
        {
            await _hubContext.Clients
                .Group(driverUserId.ToString())
                .SendAsync("ReceiveRideRequest", payload);
        }
        public async Task NotifyPassengerRideAcceptedAsync(Guid passengerUserId, Guid rideId)
        {
            await _hubContext.Clients
                .Group(passengerUserId.ToString())
                .SendAsync("RideAccepted", rideId);
        }

        public async Task NotifyPassengerRideFailedAsync(Guid passengerUserId, Guid rideId)
        {
            await _hubContext.Clients
                .Group(passengerUserId.ToString())
                .SendAsync("RideFailed", rideId);
        }

        public async Task NotifyPassengerRideCancelledAsync(Guid passengerUserId, Guid rideId)
        {
            await _hubContext.Clients
                .Group(passengerUserId.ToString())
                .SendAsync("RideCancelled", rideId);
        }
        public async Task NotifyRideStartedAsync(Guid passengerUserId, Guid rideId)
        {
            await _hubContext.Clients
                .Group(passengerUserId.ToString())
                .SendAsync("RideStarted", rideId);
        }

        public async Task NotifyRideCompletedAsync(Guid passengerUserId, Guid rideId)
        {
            await _hubContext.Clients
                .Group(passengerUserId.ToString())
                .SendAsync("RideCompleted", rideId);
        }
    }
}
