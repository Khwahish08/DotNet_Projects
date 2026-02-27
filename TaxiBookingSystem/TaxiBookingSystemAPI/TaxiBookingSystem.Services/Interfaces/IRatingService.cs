using TaxiBookingSystem.DTOs.Rating;

namespace TaxiBookingSystem.Services.Interfaces
{
    public interface IRatingService
    {
        Task AddRatingAsync(Guid userId, CreateRatingDto dto);
    }
}
