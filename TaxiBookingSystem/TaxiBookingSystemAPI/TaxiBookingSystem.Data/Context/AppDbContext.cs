using Microsoft.AspNetCore.Http;
using System.Reflection;
using System.Security.Claims;

namespace TaxiBookingSystem.Data.Context;

public class AppDbContext : DbContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AppDbContext(
        DbContextOptions<AppDbContext> options,
        IHttpContextAccessor httpContextAccessor)
        : base(options)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<DriverVehicle> DriverVehicles => Set<DriverVehicle>();
    public DbSet<VehicleType> VehicleTypes => Set<VehicleType>();
    public DbSet<Ride> Rides => Set<Ride>();
    public DbSet<RideStatus> RideStatuses => Set<RideStatus>();
    public DbSet<RideRequest> RideRequests => Set<RideRequest>();
    public DbSet<RideRequestStatus> RideRequestStatuses => Set<RideRequestStatus>();
    public DbSet<Rating> Ratings => Set<Rating>();
    public DbSet<CancellationReason> CancellationReasons => Set<CancellationReason>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureUser(modelBuilder);
        ConfigureDriver(modelBuilder);
        ConfigureRide(modelBuilder);
        ConfigureRating(modelBuilder);
        ConfigureRideRequest(modelBuilder);

        ApplySoftDeleteFilter(modelBuilder);

        SeedData(modelBuilder);
    }

    private void ConfigureUser(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasOne(u => u.UserRole)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.UserRoleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<User>()
            .HasOne(u => u.DriverProfile)
            .WithOne(d => d.User)
            .HasForeignKey<Driver>(d => d.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private void ConfigureDriver(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Driver>()
            .Property(d => d.RowVersion)
            .IsRowVersion();

        modelBuilder.Entity<Driver>()
            .HasOne(d => d.DriverVehicle)
            .WithOne(dv => dv.Driver)
            .HasForeignKey<DriverVehicle>(dv => dv.DriverId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DriverVehicle>()
            .HasOne(dv => dv.VehicleType)
            .WithMany(v => v.DriverVehicles)
            .HasForeignKey(dv => dv.VehicleTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<VehicleType>()
            .Property(v => v.BaseFare)
            .HasPrecision(18, 2);

        modelBuilder.Entity<VehicleType>()
            .Property(v => v.PerKmRate)
            .HasPrecision(18, 2);

        modelBuilder.Entity<VehicleType>()
            .Property(v => v.PerMinuteRate)
            .HasPrecision(18, 2);
    }

    private void ConfigureRide(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ride>()
            .HasOne(r => r.Passenger)
            .WithMany(u => u.PassengerRides)
            .HasForeignKey(r => r.PassengerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ride>()
            .HasOne(r => r.Driver)
            .WithMany(d => d.Rides)
            .HasForeignKey(r => r.DriverId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ride>()
            .HasOne(r => r.VehicleType)
            .WithMany()
            .HasForeignKey(r => r.VehicleTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ride>()
            .HasOne(r => r.RideStatus)
            .WithMany()
            .HasForeignKey(r => r.RideStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ride>()
            .HasOne(r => r.CancellationReason)
            .WithMany(c => c.Rides)
            .HasForeignKey(r => r.CancellationReasonId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Ride>()
            .Property(r => r.EstimatedFare)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Ride>()
            .Property(r => r.CancellationFee)
            .HasPrecision(18, 2);
    }

    private void ConfigureRating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Rating>()
            .HasOne(r => r.Ride)
            .WithMany()
            .HasForeignKey(r => r.RideId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Rating>()
            .HasOne(r => r.GivenByUser)
            .WithMany()
            .HasForeignKey(r => r.GivenByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Rating>()
            .HasOne(r => r.GivenToUser)
            .WithMany()
            .HasForeignKey(r => r.GivenToUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private void ConfigureRideRequest(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RideRequest>()
            .HasOne(rr => rr.Ride)
            .WithMany(r => r.RideRequests)
            .HasForeignKey(rr => rr.RideId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<RideRequest>()
            .HasOne(rr => rr.Driver)
            .WithMany()
            .HasForeignKey(rr => rr.DriverId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RideRequest>()
            .HasOne(rr => rr.RideRequestStatus)
            .WithMany()
            .HasForeignKey(rr => rr.RideRequestStatusId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ApplySoftDeleteFilter(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(AppDbContext)
                    .GetMethod(nameof(SetSoftDeleteFilter), BindingFlags.NonPublic | BindingFlags.Static)!
                    .MakeGenericMethod(entityType.ClrType);

                method.Invoke(null, new object[] { modelBuilder });
            }
        }
    }

    private static void SetSoftDeleteFilter<TEntity>(ModelBuilder modelBuilder)
        where TEntity : BaseEntity
    {
        modelBuilder.Entity<TEntity>()
            .HasQueryFilter(e => !e.IsDeleted);
    }

    public override int SaveChanges()
    {
        ApplyAuditInformation();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditInformation();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyAuditInformation()
    {
        var entries = ChangeTracker.Entries<BaseEntity>();
        var currentUserId = GetCurrentUserId();

        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedDate = DateTime.UtcNow;
                    entry.Entity.CreatedByUserId = currentUserId;
                    entry.Entity.IsDeleted = false;
                    break;

                case EntityState.Modified:
                    entry.Property(e => e.CreatedDate).IsModified = false;
                    entry.Property(e => e.CreatedByUserId).IsModified = false;

                    entry.Entity.UpdatedDate = DateTime.UtcNow;
                    entry.Entity.UpdatedByUserId = currentUserId;
                    break;

                case EntityState.Deleted:
                    entry.State = EntityState.Modified;

                    entry.Entity.IsDeleted = true;
                    entry.Entity.UpdatedDate = DateTime.UtcNow;
                    entry.Entity.UpdatedByUserId = currentUserId;
                    break;
            }
        }
    }

    private Guid? GetCurrentUserId()
    {
        var userId = _httpContextAccessor
            .HttpContext?
            .User?
            .FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(userId, out var parsedId)
            ? parsedId
            : null;
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        var passengerRoleId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var driverRoleId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var adminRoleId = Guid.Parse("33333333-3333-3333-3333-333333333333");

        var adminUserId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

        modelBuilder.Entity<UserRole>().HasData(
            new UserRole { Id = passengerRoleId, UserRoleName = "Passenger", CreatedDate = new DateTime(2026, 2, 20) },
            new UserRole { Id = driverRoleId, UserRoleName = "Driver", CreatedDate = new DateTime(2026, 2, 20) },
            new UserRole { Id = adminRoleId, UserRoleName = "Admin", CreatedDate = new DateTime(2026, 2, 20) }
        );

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = adminUserId,
                FullName = "System Admin",
                Email = "admin@company.com",
                PhoneNumber = null,
                PasswordHash = "AQAAAAEAACcQAAAAECBR2/oJ/oAp9jNYqbTMN3LizXIJhOLnSPfwvXSSSHxtCzwJQh+OxTFTCNie+9ycHw==",
                UserRoleId = adminRoleId,
                CreatedDate = new DateTime(2026, 2, 20),
                CreatedByUserId = null,
                IsDeleted = false
            }
        );

        modelBuilder.Entity<CancellationReason>().HasData(
            new CancellationReason
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444441"),
                ReasonText = "Driver requested Cancellation",
                CreatedDate = new DateTime(2026, 2, 20),
                CreatedByUserId = adminUserId
            },
            new CancellationReason
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444442"),
                ReasonText = "Driver arrived early",
                CreatedDate = new DateTime(2026, 2, 20),
                CreatedByUserId = adminUserId
            },
            new CancellationReason
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444443"),
                ReasonText = "Wait time was too long",
                CreatedDate = new DateTime(2026, 2, 20),
                CreatedByUserId = adminUserId
            },
            new CancellationReason
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                ReasonText = "Could not find driver",
                CreatedDate = new DateTime(2026, 2, 20),
                CreatedByUserId = adminUserId
            },
            new CancellationReason
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444445"),
                ReasonText = "Wrong pickup location",
                CreatedDate = new DateTime(2026, 2, 20),
                CreatedByUserId = adminUserId
            },
            new CancellationReason
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444446"),
                ReasonText = "Other",
                CreatedDate = new DateTime(2026, 2, 20),
                CreatedByUserId = adminUserId
            }
        );

        modelBuilder.Entity<VehicleType>().HasData(
            new VehicleType
            {
                Id = Guid.Parse("77777777-0000-0000-0000-000000000001"),
                Name = "Bike",
                BaseFare = 20m,
                PerKmRate = 8m,
                PerMinuteRate = 1m,
                IsActive = true,
                CreatedDate = new DateTime(2026, 2, 20),
                CreatedByUserId = adminUserId,
                IsDeleted = false
            },

            new VehicleType
            {
                Id = Guid.Parse("77777777-0000-0000-0000-000000000002"),
                Name = "Auto",
                BaseFare = 30m,
                PerKmRate = 12m,
                PerMinuteRate = 1.5m,
                IsActive = true,
                CreatedDate = new DateTime(2026, 2, 20),
                CreatedByUserId = adminUserId,
                IsDeleted = false
            },

            new VehicleType
            {
                Id = Guid.Parse("77777777-0000-0000-0000-000000000003"),
                Name = "Car",
                BaseFare = 50m,
                PerKmRate = 15m,
                PerMinuteRate = 2m,
                IsActive = true,
                CreatedDate = new DateTime(2026, 2, 20),
                CreatedByUserId = adminUserId,
                IsDeleted = false
            }
        );

        modelBuilder.Entity<RideRequestStatus>().HasData(
            new RideRequestStatus
            {
                Id = Guid.Parse("55555555-0000-0000-0000-000000000001"),
                RideRequestStatusName = "Pending",
                CreatedDate = new DateTime(2026, 2, 20),
                CreatedByUserId = adminUserId
            },
            new RideRequestStatus
            {
                Id = Guid.Parse("55555555-0000-0000-0000-000000000002"),
                RideRequestStatusName = "Accepted",
                CreatedDate = new DateTime(2026, 2, 20),
                CreatedByUserId = adminUserId
            },
            new RideRequestStatus
            {
                Id = Guid.Parse("55555555-0000-0000-0000-000000000003"),
                RideRequestStatusName = "Rejected",
                CreatedDate = new DateTime(2026, 2, 20),
                CreatedByUserId = adminUserId
            },
            new RideRequestStatus
            {
                Id = Guid.Parse("55555555-0000-0000-0000-000000000004"),
                RideRequestStatusName = "Expired",
                CreatedDate = new DateTime(2026, 2, 20),
                CreatedByUserId = adminUserId
            }
        );

        modelBuilder.Entity<RideStatus>().HasData(
            new RideStatus { Id = Guid.Parse("66666666-0000-0000-0000-000000000001"), RideStatusName = "Requested", CreatedDate = new DateTime(2026, 2, 20), CreatedByUserId = adminUserId },
            new RideStatus { Id = Guid.Parse("66666666-0000-0000-0000-000000000002"), RideStatusName = "Accepted", CreatedDate = new DateTime(2026, 2, 20), CreatedByUserId = adminUserId },
            new RideStatus { Id = Guid.Parse("66666666-0000-0000-0000-000000000004"), RideStatusName = "Started", CreatedDate = new DateTime(2026, 2, 20), CreatedByUserId = adminUserId },
            new RideStatus { Id = Guid.Parse("66666666-0000-0000-0000-000000000005"), RideStatusName = "Completed", CreatedDate = new DateTime(2026, 2, 20), CreatedByUserId = adminUserId },
            new RideStatus { Id = Guid.Parse("66666666-0000-0000-0000-000000000006"), RideStatusName = "Failed", CreatedDate = new DateTime(2026, 2, 20), CreatedByUserId = adminUserId },
            new RideStatus { Id = Guid.Parse("66666666-0000-0000-0000-000000000007"), RideStatusName = "Cancelled", CreatedDate = new DateTime(2026, 2, 20), CreatedByUserId = adminUserId }
        );

    }

}