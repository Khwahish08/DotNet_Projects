namespace TaxiBookingSystem.Data.Repositories.Interfaces
{
    public interface IRideRequestRepository : IGenericRepository<RideRequest>
    {
        Task<RideRequest?> GetWithDetailsAsync(Guid id);
        Task<List<RideRequest>> GetPendingRequestsForDriver(Guid driverId);
    }
}
