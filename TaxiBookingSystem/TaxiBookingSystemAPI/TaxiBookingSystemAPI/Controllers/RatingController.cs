using TaxiBookingSystem.DTOs.Rating;

namespace TaxiBookingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RatingController : ControllerBase
    {
        private readonly IRatingService _ratingService;
        private readonly ILogger<RatingController> _logger;

        public RatingController(IRatingService ratingService, ILogger<RatingController> logger)
        {
            _ratingService = ratingService;
            _logger = logger;
        }

        private Guid GetUserId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.Parse(userId!);
        }

        [HttpPost]
        public async Task<IActionResult> AddRating([FromBody] CreateRatingDto dto)
        {
            var userId = GetUserId();
            _logger.LogInformation("User {UserId} attempting to rate ride {RideId}", userId, dto.RideId);

            await _ratingService.AddRatingAsync(userId, dto);

            _logger.LogInformation(
                "User {UserId} successfully submitted rating for ride {RideId} with {Stars} stars",
                userId,
                dto.RideId,
                dto.Stars
            );

            return Ok(new
            {
                message = "Rating submitted successfully."
            });
        }
    }
}