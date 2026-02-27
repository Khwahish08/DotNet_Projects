using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxiBookingSystem.Models.Entities;

namespace TaxiBookingSystem.Data.Repositories.Interfaces
{
    public interface IRideRepository : IGenericRepository<Ride>
    {
        Task<Ride?> GetRideWithDetailsAsync(Guid rideId);
        Task<List<Ride>> GetPassengerRidesAsync(Guid passengerId);
        Task<List<Ride>> GetDriverRidesAsync(Guid driverId);
        Task<bool> HasUnpaidRideAsync(Guid passengerId);
    }
}
