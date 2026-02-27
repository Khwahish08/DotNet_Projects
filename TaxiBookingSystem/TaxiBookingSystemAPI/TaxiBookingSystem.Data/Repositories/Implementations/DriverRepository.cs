namespace TaxiBookingSystem.Data.Repositories.Implementations
{
    public class DriverRepository : GenericRepository<Driver>, IDriverRepository
    {
        public DriverRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Driver> GetByUserIdAsync(Guid userId)
        {
            return await _dbSet
                .Include(d => d.User)
                .Include(d => d.DriverVehicle)
                .FirstOrDefaultAsync(d => d.UserId == userId);
        }

        public async Task<List<Driver>> GetPendingApprovalAsync()
        {
            return await _dbSet
                .Where(d => !d.IsApproved)
                .Include(d => d.User)
                .Include(d => d.DriverVehicle)
                .ToListAsync();
        }

        public async Task<List<Driver>> GetApprovedDriversAsync()
        {
            return await _dbSet
                .Where(d => d.IsApproved)
                .Include(d => d.User)
                .Include(d=>d.DriverVehicle)
                .ToListAsync();
        }

        public async Task<List<Driver>> GetAvailableDriversAsync()
        {
            return await _context.Drivers
                .Where(d => d.IsOnline && d.IsAvailable && d.IsApproved)
                .ToListAsync();
        }
    }
}
