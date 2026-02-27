using TaxiBookingSystem.DTOs.Driver;

namespace TaxiBookingSystem.Services.Interfaces
{
    public interface IDriverService
    {
        Task RegisterDriverAsync(Guid userId, RegisterDriverDto dto);
        Task ApproveDriverAsync(Guid driverId);
        Task ToggleOnlineAsync(Guid userId, bool isOnline);
        Task GoOnlineAsync(Guid userId, GoOnlineDto dto);
        Task UpdateLocationAsync(Guid userId, UpdateDriverLocationDto dto);
        Task<DriverResponseDto> GetDriverProfileAsync(Guid userId);
        Task<List<DriverDetailsDto>> GetPendingDriversAsync();
        Task<List<DriverDetailsDto>> GetApprovedDriversAsync();
        Task DiscardDriverAsync(Guid driverId);
    }
}
