namespace TaxiBookingSystem.Services.Interfaces
{
    public interface IRideResponseTracker
    {
        Task<bool> WaitForResponseAsync(Guid rideRequestId, int timeoutSeconds);
        void SetAccepted(Guid rideRequestId);
        void SetRejected(Guid rideRequestId);
    }
}
