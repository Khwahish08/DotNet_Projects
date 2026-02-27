namespace TaxiBookingSystem.Data.Repositories.Implementations
{
    public class RideRepository : GenericRepository<Ride>, IRideRepository
    {
        public RideRepository(AppDbContext context) : base(context) { }

        public async Task<Ride> GetRideWithDetailsAsync(Guid rideId)
        {
            return await _dbSet
                .Include(r => r.Driver)
                    .ThenInclude(d => d.User)
                .Include(r => r.Driver)
                    .ThenInclude(d => d.DriverVehicle)
                .Include(r => r.RideStatus)
                .FirstOrDefaultAsync(r => r.Id == rideId);
        }

        public async Task<List<Ride>> GetPassengerRidesAsync(Guid passengerId)
            => await _dbSet.Where(r => r.PassengerId == passengerId).ToListAsync();

        public async Task<List<Ride>> GetDriverRidesAsync(Guid driverId)
            => await _dbSet.Where(r => r.DriverId == driverId).ToListAsync();

        public async Task<bool> HasUnpaidRideAsync(Guid passengerId)
        {
            return await _context.Rides.AnyAsync(r =>
                r.PassengerId == passengerId &&
                !r.IsPaid &&
                (
                    r.RideStatus.RideStatusName == "Completed" ||
                    (r.RideStatus.RideStatusName == "Cancelled" && r.CancellationFee != null)
                )
            );
        }
    }
}
