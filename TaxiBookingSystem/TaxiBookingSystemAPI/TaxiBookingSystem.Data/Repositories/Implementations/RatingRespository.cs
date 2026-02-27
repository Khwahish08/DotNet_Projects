namespace TaxiBookingSystem.Data.Repositories.Implementations
{
    public class RatingRepository : GenericRepository<Rating>, IRatingRepository
    {
        private readonly AppDbContext _context;

        public RatingRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Rating> GetByRideAndUserAsync(Guid rideId, Guid userId)
        {
            return await _context.Ratings
                .AsNoTracking()
                .FirstOrDefaultAsync(r =>
                    r.RideId == rideId &&
                    r.GivenByUserId == userId);
        }
    }
}
