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
    }
}
