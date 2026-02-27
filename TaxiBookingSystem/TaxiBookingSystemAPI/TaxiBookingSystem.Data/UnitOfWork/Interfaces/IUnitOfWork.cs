using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxiBookingSystem.Data.Repositories.Interfaces;
using TaxiBookingSystem.Models.Entities;

namespace TaxiBookingSystem.Data.UnitOfWork.Interfaces
{
    public interface IUnitOfWork
    {
        IUserRepository Users { get; }
        IGenericRepository<UserRole> UserRoles { get; }
        IGenericRepository<RideRequestStatus> RideRequestStatuses { get; }
        IGenericRepository<RideStatus> RideStatuses { get; }
        IRideRepository Rides { get; }
        IRideRequestRepository RideRequests { get; }
        IDriverRepository Drivers { get; }
        IGenericRepository<DriverVehicle> DriverVehicles { get; }
        IGenericRepository<VehicleType> VehicleTypes { get; }
        IRatingRepository Ratings { get; }
        IGenericRepository<CancellationReason> CancellationReasons { get; }

        Task<int> SaveChangesAsync();
    }
}
