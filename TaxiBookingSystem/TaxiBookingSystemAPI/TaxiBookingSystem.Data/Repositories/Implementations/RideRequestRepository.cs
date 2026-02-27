namespace TaxiBookingSystem.Data.Repositories.Implementations
{
    public class RideRequestRepository : GenericRepository<RideRequest>, IRideRequestRepository
    {
        public RideRequestRepository(AppDbContext context) : base(context) { }

        public async Task<RideRequest> GetWithDetailsAsync(Guid id)
        {
            return await _dbSet
                .Include(r => r.Ride)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<RideRequest>> GetPendingRequestsForDriver(Guid driverId)
        {
            return await _dbSet
                .Where(r => r.DriverId == driverId)
                .ToListAsync();
        }
    }
}
