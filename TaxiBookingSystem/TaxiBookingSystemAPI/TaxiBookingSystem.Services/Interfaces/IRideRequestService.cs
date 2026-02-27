namespace TaxiBookingSystem.Services.Interfaces
{
    public interface IRideRequestService
    {
        Task DispatchRideAsync(Guid rideId);
        Task AcceptRideRequestAsync(Guid driverId, Guid rideRequestId);
        Task RejectRideRequestAsync(Guid driverId, Guid rideRequestId);
    }
}
