namespace TaxiBookingSystem.API.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IDriverService _driverService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            IDriverService driverService,
            ILogger<AdminController> logger)
        {
            _driverService = driverService;
            _logger = logger;
        }

        [HttpGet("pending-drivers")]
        public async Task<IActionResult> GetPendingDrivers()
        {
            _logger.LogInformation("Admin requested pending drivers");

            var drivers = await _driverService.GetPendingDriversAsync();

            _logger.LogInformation("Returned {Count} pending drivers", drivers.Count);

            return Ok(drivers);
        }

        [HttpGet("approved-drivers")]
        public async Task<IActionResult> GetApprovedDrivers()
        {
            _logger.LogInformation("Admin requested approved drivers");

            var drivers = await _driverService.GetApprovedDriversAsync();

            _logger.LogInformation("Returned {Count} approved drivers", drivers.Count);

            return Ok(drivers);
        }

        [HttpPut("approve-driver/{driverId}")]
        public async Task<IActionResult> ApproveDriver(Guid driverId)
        {
            _logger.LogInformation("Admin approving driver {DriverId}", driverId);

            await _driverService.ApproveDriverAsync(driverId);

            _logger.LogInformation("Driver {DriverId} approved", driverId);

            return Ok(new { message = "Driver approved successfully." });
        }

        [HttpPut("reject-driver/{driverId}")]
        public async Task<IActionResult> RejectDriver(Guid driverId)
        {
            _logger.LogWarning("Admin rejecting driver {DriverId}", driverId);

            await _driverService.DiscardDriverAsync(driverId);

            _logger.LogWarning("Driver {DriverId} rejected", driverId);

            return Ok(new { message = "Driver rejected successfully." });
        }

        [HttpPut("discard-driver/{driverId}")]
        public async Task<IActionResult> DiscardDriver(Guid driverId)
        {
            _logger.LogWarning("Admin discarding driver {DriverId}", driverId);

            await _driverService.DiscardDriverAsync(driverId);

            _logger.LogWarning("Driver {DriverId} discarded", driverId);

            return Ok(new { message = "Driver discarded successfully." });
        }
    }
}