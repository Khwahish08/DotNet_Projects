using TaxiBookingSystem.DTOs.Ride;

namespace TaxiBookingSystem.Services.Interfaces
{
    public interface IRideService
    {
        Task<RideResponseDto> CreateRideAsync(Guid passengerId, CreateRideDto dto);
        Task StartRideAsync(Guid driverId, StartRideDto dto);
        Task CompleteRideAsync(Guid driverId, Guid rideId);
        Task PayRideAsync(Guid passengerId, Guid rideId);
        Task CancelRideAsync(Guid userId, CancelRideDto dto);
        Task<List<EstimateFareResponseDto>> EstimateFareAsync(EstimateRideDto dto);
        Task<List<CancellationReasonDto>> GetCancellationReasonsAsync();
        Task<List<RideDetailsDto>> GetDriverRidesAsync(Guid userId);
        Task<List<RideDetailsDto>> GetPassengerRidesAsync(Guid userId);
        Task<List<RideDetailsDto>> GetAllRidesAsync();
        Task<RideDetailsDto> GetRideDetailsAsync(Guid rideId);
    }
}
