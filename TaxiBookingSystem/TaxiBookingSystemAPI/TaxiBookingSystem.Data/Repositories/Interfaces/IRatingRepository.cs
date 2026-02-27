namespace TaxiBookingSystem.Data.Repositories.Interfaces
{
    public interface IRatingRepository : IGenericRepository<Rating>
    {
        Task<Rating?> GetByRideAndUserAsync(Guid rideId, Guid userId);
    }
}
