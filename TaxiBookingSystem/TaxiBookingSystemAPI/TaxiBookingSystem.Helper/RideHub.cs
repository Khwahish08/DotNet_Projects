using Microsoft.AspNetCore.SignalR;

namespace TaxiBookingSystem.Helper
{
    public class RideHub : Hub
    {
        public async Task JoinDriverGroup(string driverUserId)
        {
            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                driverUserId);
        }
    }
}
