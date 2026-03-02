using TaxiBookingSystem.DTOs.Rating;

public class RatingService : IRatingService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<RatingService> _logger;

    public RatingService(IUnitOfWork unitOfWork, ILogger<RatingService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task AddRatingAsync(Guid userId, CreateRatingDto dto)
    {
        _logger.LogInformation(
            "Passenger {UserId} attempting to rate ride {RideId}",
            userId,
            dto.RideId);

        var ride = await _unitOfWork.Rides
            .Query()
            .Include(r => r.RideStatus)
            .FirstOrDefaultAsync(r => r.Id == dto.RideId);

        if (ride == null)
            throw new NotFoundException("Ride not found.");

        if (ride.PassengerId != userId)
            throw new UnauthorizedException("Only passenger can rate this ride.");

        if (ride.RideStatus == null ||
            !ride.RideStatus.RideStatusName.Equals("Completed", StringComparison.OrdinalIgnoreCase))
            throw new BadRequestException("Ride is not completed yet.");

        if (!ride.IsPaid)
            throw new BadRequestException("You must pay before rating.");

        if (ride.DriverId == null)
            throw new BadRequestException("Ride does not have an assigned driver.");

        var existingRating = await _unitOfWork.Ratings
            .GetByRideAndUserAsync(dto.RideId, userId);

        if (existingRating != null)
            throw new ConflictException("You have already rated this ride.");
        
        var driver = await _unitOfWork.Drivers.GetByIdAsync(ride.DriverId.Value);

        if (driver == null)
            throw new NotFoundException("Driver not found.");

        var rating = new Rating
        {
            RideId = dto.RideId,
            GivenByUserId = userId,          
            GivenToUserId = driver.UserId,   
            Score = dto.Stars,
            Comment = dto.Comment
        };

        await _unitOfWork.Ratings.AddAsync(rating);

        UpdateDriverAverageRating(driver, dto.Stars);

        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "Passenger {UserId} rated driver {DriverId} with {Stars} stars for ride {RideId}",
            userId,
            driver.Id,
            dto.Stars,
            dto.RideId);
    }

    private void UpdateDriverAverageRating(Driver driver, int stars)
    {
        var previousTotal = driver.TotalRatings;

        driver.TotalRatings += 1;

        driver.AverageRating =
            ((driver.AverageRating * previousTotal) + stars)
            / driver.TotalRatings;

        _unitOfWork.Drivers.Update(driver);
    }
}
