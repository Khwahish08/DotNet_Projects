using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AssetManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AssetManagement.Data.Context
{
    public class AppDbContext : DbContext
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
