using TaxiBookingSystem.Data.Context;
using TaxiBookingSystem.Data.Repositories.Implementations;
using TaxiBookingSystem.Data.Repositories.Interfaces;
using TaxiBookingSystem.Data.UnitOfWork.Interfaces;
using TaxiBookingSystem.Models.Entities;

namespace TaxiBookingSystem.Data.UnitOfWork.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;

            Users = new UserRepository(context);
            UserRoles = new GenericRepository<UserRole>(context);
            Drivers = new DriverRepository(context);
            DriverVehicles = new GenericRepository<DriverVehicle>(context);
            Rides = new RideRepository(context);
            RideStatuses = new GenericRepository<RideStatus>(context);
            RideRequests = new RideRequestRepository(context);
            RideRequestStatuses = new GenericRepository<RideRequestStatus>(context);
            Ratings = new RatingRepository(context);
            VehicleTypes = new GenericRepository<VehicleType>(context);
            CancellationReasons = new GenericRepository<CancellationReason>(context);
        }

        public IUserRepository Users { get; }
        public IGenericRepository<UserRole> UserRoles { get; }
        public IRideRepository Rides { get; }
        public IRideRequestRepository RideRequests { get; }
        public IGenericRepository<RideRequestStatus> RideRequestStatuses { get; }
        public IGenericRepository<RideStatus> RideStatuses { get; }
        public IDriverRepository Drivers { get; }
        public IGenericRepository<DriverVehicle> DriverVehicles { get; }
        public IRatingRepository Ratings { get; }
        public IGenericRepository<VehicleType> VehicleTypes { get; }
        public IGenericRepository<CancellationReason> CancellationReasons { get; }

        public async Task<int> SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}