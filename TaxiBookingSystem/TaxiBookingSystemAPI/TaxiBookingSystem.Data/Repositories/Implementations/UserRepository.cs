namespace TaxiBookingSystem.Data.Repositories.Implementations
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await _dbSet
                .Include(u => u.UserRole)
                .FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}
