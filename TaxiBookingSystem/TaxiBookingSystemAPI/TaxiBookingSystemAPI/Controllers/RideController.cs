using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaxiBookingSystem.DTOs.Ride;
using TaxiBookingSystem.Services.Interfaces;

namespace TaxiBookingSystem.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class RideController : ControllerBase
    {
        private readonly IRideService _rideService;
        private readonly ILogger<RideController> _logger;

        public RideController(IRideService rideService, ILogger<RideController> logger)
        {
            _rideService = rideService;
            _logger = logger;
        }

        private Guid GetUserId() =>
            Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        [HttpGet("{rideId}")]
        public async Task<IActionResult> GetRide(Guid rideId)
        {
            _logger.LogInformation("User requesting details for ride {RideId}", rideId);
            var ride = await _rideService.GetRideDetailsAsync(rideId);
            _logger.LogInformation("Ride details retrieved for ride {RideId}", rideId);
            return Ok(ride);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllRides()
        {
            _logger.LogInformation("Admin requesting all rides");
            var rides = await _rideService.GetAllRidesAsync();
            _logger.LogInformation("Retrieved {Count} rides for admin", rides.Count);
            return Ok(rides);
        }

        [HttpGet("passenger-rides")]
        public async Task<IActionResult> GetPassengerRides()
        {
            var userId = GetUserId();
            _logger.LogInformation("Passenger {UserId} requesting ride history", userId);

            var rides = await _rideService.GetPassengerRidesAsync(userId);
            _logger.LogInformation("Retrieved {Count} rides for passenger {UserId}", rides.Count, userId);

            return Ok(rides);
        }

        [HttpGet("driver-rides")]
        public async Task<IActionResult> GetDriverRides()
        {
            var userId = GetUserId();
            _logger.LogInformation("Driver {UserId} requesting ride history", userId);

            var rides = await _rideService.GetDriverRidesAsync(userId);
            _logger.LogInformation("Retrieved {Count} rides for driver {UserId}", rides.Count, userId);

            return Ok(rides);
        }

        [HttpGet("cancellation-reasons")]
        public async Task<IActionResult> GetCancellationReasons()
        {
            _logger.LogInformation("User requesting cancellation reasons");
            var reasons = await _rideService.GetCancellationReasonsAsync();
            _logger.LogInformation("Retrieved {Count} cancellation reasons", reasons.Count);
            return Ok(reasons);
        }

        [HttpGet("active-passenger")]
        public async Task<IActionResult> GetActivePassengerRide()
        {
            var userId = GetUserId();
            var ride = await _rideService.GetActiveRideForPassengerAsync(userId);

            if (ride == null)
                return NoContent(); 

            return Ok(ride);
        }

        [Authorize(Roles = "Driver")]
        [HttpGet("active-driver")]
        public async Task<IActionResult> GetActiveDriverRide()
        {
            var userId = GetUserId();
            var ride = await _rideService.GetActiveRideForDriverAsync(userId);
            return Ok(ride);
        }

        [HttpGet("vehicle-types")]
        public async Task<IActionResult> GetVehicleTypes()
        {
            _logger.LogInformation("User requesting vehicle types");
            var types = await _rideService.GetVehicleTypesAsync();
            _logger.LogInformation("Returned {Count} vehicle types", types.Count);
            return Ok(types);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRide([FromBody] CreateRideDto dto)
        {
            var passengerId = GetUserId();
            _logger.LogInformation(
                "Passenger {PassengerId} attempting to create ride from {Pickup} to {Drop}",
                passengerId,
                dto.PickupLocation,
                dto.DropLocation
            );

            var result = await _rideService.CreateRideAsync(passengerId, dto);

            _logger.LogInformation(
                "Ride {RideId} created successfully for passenger {PassengerId} with estimated fare {EstimatedFare}",
                result.RideId,
                passengerId,
                result.EstimatedFare
            );

            return Ok(result);
        }

        [HttpPost("estimate")]
        public async Task<IActionResult> EstimateFare([FromBody] EstimateRideDto dto)
        {
            _logger.LogInformation(
                "User requesting fare estimate from {PickupLat},{PickupLon} to {DropLat},{DropLon}",
                dto.PickupLatitude,
                dto.PickupLongitude,
                dto.DropLatitude,
                dto.DropLongitude
            );

            var result = await _rideService.EstimateFareAsync(dto);

            _logger.LogInformation("Fare estimates calculated for {Count} vehicle types", result.Count);

            return Ok(result);
        }

        [Authorize(Roles = "Driver")]
        [HttpPost("start")]
        public async Task<IActionResult> StartRide([FromBody] StartRideDto dto)
        {
            var driverId = GetUserId();
            _logger.LogInformation("Driver {DriverId} attempting to start ride {RideId}", driverId, dto.RideId);

            await _rideService.StartRideAsync(driverId, dto);

            _logger.LogInformation("Driver {DriverId} started ride {RideId}", driverId, dto.RideId);

            return Ok("Ride started successfully.");
        }

        [Authorize(Roles = "Driver")]
        [HttpPost("{rideId}/complete")]
        public async Task<IActionResult> CompleteRide(Guid rideId)
        {
            var driverId = GetUserId();
            _logger.LogInformation("Driver {DriverId} attempting to complete ride {RideId}", driverId, rideId);

            await _rideService.CompleteRideAsync(driverId, rideId);

            _logger.LogInformation("Driver {DriverId} completed ride {RideId}", driverId, rideId);

            return Ok("Ride completed successfully.");
        }

        [HttpPost("{rideId}/pay")]
        public async Task<IActionResult> PayRide(Guid rideId)
        {
            var passengerId = GetUserId();
            _logger.LogInformation("Passenger {PassengerId} attempting to pay for ride {RideId}", passengerId, rideId);

            await _rideService.PayRideAsync(passengerId, rideId);

            _logger.LogInformation("Passenger {PassengerId} successfully paid for ride {RideId}", passengerId, rideId);

            return Ok("Ride paid successfully.");
        }

        [HttpPost("cancel")]
        public async Task<IActionResult> CancelRide([FromBody] CancelRideDto dto)
        {
            var userId = GetUserId();
            _logger.LogInformation("User {UserId} attempting to cancel ride {RideId}", userId, dto.RideId);

            await _rideService.CancelRideAsync(userId, dto);

            _logger.LogInformation("User {UserId} successfully cancelled ride {RideId}", userId, dto.RideId);

            return Ok("Ride cancelled successfully.");
        }
    }
}