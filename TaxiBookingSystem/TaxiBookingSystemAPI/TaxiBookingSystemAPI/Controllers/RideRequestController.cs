namespace TaxiBookingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RideRequestController : ControllerBase
    {
        private readonly IRideRequestService _rideRequestService;
        private readonly ILogger<RideRequestController> _logger;

        public RideRequestController(IRideRequestService rideRequestService, ILogger<RideRequestController> logger)
        {
            _rideRequestService = rideRequestService;
            _logger = logger;
        }

        private Guid GetUserId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.Parse(userId!);
        }

        [HttpPost("accept/{rideRequestId}")]
        [Authorize(Roles = "Driver")]
        public async Task<IActionResult> AcceptRide(Guid rideRequestId)
        {
            var driverId = GetUserId();
            _logger.LogInformation("Driver {DriverId} attempting to accept ride request {RideRequestId}", driverId, rideRequestId);

            await _rideRequestService.AcceptRideRequestAsync(driverId, rideRequestId);

            _logger.LogInformation("Driver {DriverId} successfully accepted ride request {RideRequestId}", driverId, rideRequestId);
            return Ok(new { message = "Ride request accepted successfully." });
        }

        [HttpPost("reject/{rideRequestId}")]
        [Authorize(Roles = "Driver")]
        public async Task<IActionResult> RejectRide(Guid rideRequestId)
        {
            var driverId = GetUserId();
            _logger.LogInformation("Driver {DriverId} attempting to reject ride request {RideRequestId}", driverId, rideRequestId);

            await _rideRequestService.RejectRideRequestAsync(driverId, rideRequestId);

            _logger.LogInformation("Driver {DriverId} rejected ride request {RideRequestId}", driverId, rideRequestId);
            return Ok(new { message = "Ride request rejected." });
        }
    }
}
