using AssetManagementSystemWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AssetManagementSystemWebAPI.Data
{
    public class AppDbContext: DbContext
    {
        public DbSet<Asset> Assets { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Hardware> Hardwares { get; set; }
        public DbSet<SoftwareLicense> SoftwareLicenses { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<AssetRequest> AssetRequests { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }
    }
}
