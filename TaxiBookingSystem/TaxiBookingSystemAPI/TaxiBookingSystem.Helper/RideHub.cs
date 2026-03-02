using Microsoft.AspNetCore.SignalR;

namespace TaxiBookingSystem.Helper
{
    public class RideHub : Hub
    {
        public async Task JoinDriverGroup(string driverUserId)
        {
            Console.WriteLine("Driver joined group: " + driverUserId);
            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                driverUserId);
        }

        public async Task JoinPassengerGroup(string passengerUserId)
        {
            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                passengerUserId);
        }
    }
}
