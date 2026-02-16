using AssetManagement.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Security.Claims;

namespace AssetManagement.Data.Context
{
    public class AppDbContext : DbContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DbSet<Asset> Assets { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Hardware> Hardwares { get; set; }
        public DbSet<SoftwareLicense> SoftwareLicenses { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<AssetRequest> AssetRequests { get; set; }
        public DbSet<AssetType> AssetTypes { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<RequestStatus> RequestStatuses { get; set; }

        public AppDbContext(
            DbContextOptions<AppDbContext> options,
            IHttpContextAccessor httpContextAccessor)
            : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureIndexes(modelBuilder);
            ConfigureRelationships(modelBuilder);
            ConfigureSoftDelete(modelBuilder);
            SeedData(modelBuilder);
        }

        private void ConfigureIndexes(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Asset>()
                .HasIndex(a => a.AssetCode)
                .IsUnique();

            modelBuilder.Entity<AssetRequest>()
                .HasIndex(r => r.AssetRequestNumber)
                .IsUnique();
        }

        private void ConfigureRelationships(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Asset>()
                .HasOne(a => a.Book)
                .WithOne(b => b.Asset)
                .HasForeignKey<Book>(b => b.AssetId);

            modelBuilder.Entity<Asset>()
                .HasOne(a => a.Hardware)
                .WithOne(h => h.Asset)
                .HasForeignKey<Hardware>(h => h.AssetId);

            modelBuilder.Entity<Asset>()
                .HasOne(a => a.SoftwareLicense)
                .WithOne(s => s.Asset)
                .HasForeignKey<SoftwareLicense>(s => s.AssetId);
        }

        private void ConfigureSoftDelete(ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (!typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                    continue;

                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var property = Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
                var condition = Expression.Equal(property, Expression.Constant(false));
                var lambda = Expression.Lambda(condition, parameter);

                modelBuilder.Entity(entityType.ClrType)
                    .HasQueryFilter(lambda);

                modelBuilder.Entity(entityType.ClrType)
                    .HasOne(typeof(User), nameof(BaseEntity.CreatedByUser))
                    .WithMany()
                    .HasForeignKey(nameof(BaseEntity.CreatedBy))
                    .OnDelete(DeleteBehavior.Restrict);

                modelBuilder.Entity(entityType.ClrType)
                    .HasOne(typeof(User), nameof(BaseEntity.UpdatedByUser))
                    .WithMany()
                    .HasForeignKey(nameof(BaseEntity.UpdatedBy))
                    .OnDelete(DeleteBehavior.Restrict);
            }
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserRole>().HasData(
                new UserRole { UserRoleId = 1, RoleName = "Admin" },
                new UserRole { UserRoleId = 2, RoleName = "Employee" }
            );

            modelBuilder.Entity<RequestStatus>().HasData(
                new RequestStatus { RequestStatusId = 1, RequestStatusName = "Approved" },
                new RequestStatus { RequestStatusId = 2, RequestStatusName = "Rejected" },
                new RequestStatus { RequestStatusId = 3, RequestStatusName = "Pending" },
                new RequestStatus { RequestStatusId = 4, RequestStatusName = "Cancelled" },
                new RequestStatus { RequestStatusId = 5, RequestStatusName = "Returned" }
            );

            modelBuilder.Entity<AssetType>().HasData(
                new AssetType { AssetTypeId = 1, AssetTypeName = "Book" },
                new AssetType { AssetTypeId = 2, AssetTypeName = "Hardware" },
                new AssetType { AssetTypeId = 3, AssetTypeName = "SoftwareLicense" }
            );
        }

        public override async Task<int> SaveChangesAsync(
     CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();

            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedBy = userId;
                    entry.Entity.CreatedDate = DateTime.UtcNow;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Property(e => e.CreatedBy).IsModified = false;
                    entry.Property(e => e.CreatedDate).IsModified = false;

                    entry.Entity.UpdatedBy = userId;
                    entry.Entity.UpdatedDate = DateTime.UtcNow;
                }
                else if (entry.State == EntityState.Deleted)
                {
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.UpdatedBy = userId;
                    entry.Entity.UpdatedDate = DateTime.UtcNow;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor?
                .HttpContext?
                .User?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (int.TryParse(userIdClaim, out int userId))
                return userId;

            return null;
        }
    }
}
