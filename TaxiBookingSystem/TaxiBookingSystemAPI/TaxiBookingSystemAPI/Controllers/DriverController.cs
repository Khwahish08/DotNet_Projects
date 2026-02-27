using TaxiBookingSystem.DTOs.Driver;

namespace TaxiBookingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DriverController : ControllerBase
    {
        private readonly IDriverService _driverService;
        private readonly ILogger<DriverController> _logger;

        public DriverController(
            IDriverService driverService,
            ILogger<DriverController> logger)
        {
            _driverService = driverService;
            _logger = logger;
        }

        private Guid GetUserId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.Parse(userId!);
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetDriverProfile()
        {
            var userId = GetUserId();
            _logger.LogInformation("Driver {DriverId} requested profile", userId);

            var result = await _driverService.GetDriverProfileAsync(userId);

            _logger.LogInformation("Driver {DriverId} profile returned", userId);

            return Ok(result);
        }

        [Authorize(Roles = "Driver")]
        [HttpPost("register-driver")]
        public async Task<IActionResult> RegisterDriver(RegisterDriverDto dto)
        {
            var userId = GetUserId();
            _logger.LogInformation("User {UserId} registering as driver", userId);

            await _driverService.RegisterDriverAsync(userId, dto);

            _logger.LogInformation("User {UserId} registered as driver successfully", userId);

            return Ok(new { message = "Driver registered successfully." });
        }

        [Authorize(Roles = "Driver")]
        [HttpPut("toggle-online")]
        public async Task<IActionResult> ToggleOnline(bool isOnline)
        {
            var userId = GetUserId();
            _logger.LogInformation(
                "Driver {DriverId} toggling online status to {IsOnline}",
                userId,
                isOnline);

            await _driverService.ToggleOnlineAsync(userId, isOnline);

            _logger.LogInformation(
                "Driver {DriverId} online status now {IsOnline}",
                userId,
                isOnline);

            return Ok(new { message = $"Driver is now {(isOnline ? "online" : "offline")}." });
        }

        [Authorize(Roles = "Driver")]
        [HttpPut("go-online")]
        public async Task<IActionResult> GoOnline(GoOnlineDto dto)
        {
            var userId = GetUserId();
            _logger.LogInformation("Driver {DriverId} going online with location", userId);

            await _driverService.GoOnlineAsync(userId, dto);

            _logger.LogInformation("Driver {DriverId} is now online at {Latitude},{Longitude}",
                userId, dto.Latitude, dto.Longitude);

            return Ok(new { message = "Driver is now online." });
        }

        [Authorize(Roles = "Driver")]
        [HttpPut("update-location")]
        public async Task<IActionResult> UpdateLocation(UpdateDriverLocationDto dto)
        {
            var userId = GetUserId();
            _logger.LogInformation("Driver {DriverId} updating location", userId);

            await _driverService.UpdateLocationAsync(userId, dto);

            _logger.LogInformation(
                "Driver {DriverId} location updated to {Latitude},{Longitude}",
                userId, dto.Latitude, dto.Longitude);

            return Ok(new { message = "Location updated successfully." });
        }
    }
}