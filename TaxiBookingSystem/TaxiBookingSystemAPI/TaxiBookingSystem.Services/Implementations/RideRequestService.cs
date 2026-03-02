using TaxiBookingSystem.DTOs.RideRequest;

namespace TaxiBookingSystem.Services.Implementations
{
    public class RideRequestService : IRideRequestService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRideNotifier _notifier;
        private readonly IRideResponseTracker _responseTracker;
        private readonly IRouteService _routeService;
        private readonly ILogger<RideRequestService> _logger;

        public RideRequestService(IUnitOfWork unitOfWork, IRideNotifier notifier, IRideResponseTracker responseTracker, IRouteService routeService, ILogger<RideRequestService> logger)
        {
            _unitOfWork = unitOfWork;
            _notifier = notifier;
            _responseTracker = responseTracker;
            _routeService = routeService;
            _logger = logger;
        }

        public async Task DispatchRideAsync(Guid rideId)
        {
            _logger.LogInformation("Dispatching ride {RideId}", rideId);

            var ride = await _unitOfWork.Rides
                .Query()
                .Include(r => r.Passenger)
                .FirstOrDefaultAsync(r => r.Id == rideId);

            if (ride == null)
            {
                _logger.LogWarning("Ride {RideId} not found for dispatch", rideId);
                throw new NotFoundException("Ride not found.");
            }

            var drivers = await GetNearbyDriversOrderedAsync(ride);

            if (!drivers.Any())
            {
                _logger.LogWarning("No nearby drivers available for ride {RideId}", rideId);
                await MarkRideAsFailedAsync(ride);
                await _notifier.NotifyPassengerRideFailedAsync(
                    ride.PassengerId,
                    ride.Id);
                return;
            }

            int attempt = 1;

            foreach (var driver in drivers)
            {
                _logger.LogInformation("Sending ride request for ride {RideId} to driver {DriverId}", ride.Id, driver.Id);

                var pendingStatusId = await GetRideRequestStatusId("Pending");

                var rideRequest = new RideRequest
                {
                    RideId = ride.Id,
                    DriverId = driver.Id,
                    RideRequestStatusId = pendingStatusId,
                    AttemptOrder = attempt++,
                    RequestedAt = DateTime.UtcNow
                };

                await _unitOfWork.RideRequests.AddAsync(rideRequest);
                await _unitOfWork.SaveChangesAsync();

                await _notifier.SendRideRequestAsync(driver.UserId, new RideRequestNotificationDto
                {
                    RideRequestId = rideRequest.Id,
                    RideId = ride.Id,
                    Pickup = ride.PickupLocation,
                    Drop = ride.DropLocation,
                    PassengerName = ride.Passenger.FullName,
                    EstimatedFare = ride.EstimatedFare,
                    EstimatedDistanceKm = ride.EstimatedDistanceKm,
                    EstimatedDurationMinutes = ride.EstimatedDurationMinutes
                });

                var accepted = await _responseTracker.WaitForResponseAsync(rideRequest.Id, 120);

                if (accepted)
                {
                    _logger.LogInformation("Driver {DriverId} accepted ride {RideId}", driver.Id, ride.Id);
                    return;
                }

                var expiredStatusId = await GetRideRequestStatusId("Expired");

                rideRequest.RideRequestStatusId = expiredStatusId;
                rideRequest.RespondedAt = DateTime.UtcNow;

                await _unitOfWork.SaveChangesAsync();
                _logger.LogInformation("Ride request {RideRequestId} expired", rideRequest.Id);
            }

            _logger.LogWarning("All ride requests expired. Marking ride {RideId} as failed.", ride.Id);
            await MarkRideAsFailedAsync(ride);
        }

        public async Task AcceptRideRequestAsync(Guid userId, Guid rideRequestId)
        {
            _logger.LogInformation("User {UserId} attempting to accept ride request {RideRequestId}", userId, rideRequestId);

            var driver = await _unitOfWork.Drivers
                .Query()
                .FirstOrDefaultAsync(d => d.UserId == userId);

            if (driver == null)
                throw new UnauthorizedException("Driver profile not found.");

            if (!driver.IsAvailable)
                throw new BadRequestException("Driver is not available.");

            var request = await _unitOfWork.RideRequests
                .Query()
                .Include(r => r.Ride)
                .FirstOrDefaultAsync(r => r.Id == rideRequestId);

            if (request == null)
                throw new NotFoundException("Ride request not found.");

            if (request.DriverId != driver.Id)
                throw new UnauthorizedException("Not your ride request.");

            if (request.Ride.DriverId != null)
                throw new ConflictException("Ride already accepted.");

            var acceptedRideRequestStatusId = await GetRideRequestStatusId("Accepted");
            var acceptedRideStatusId = await GetRideStatusId("Accepted");

            request.RideRequestStatusId = acceptedRideRequestStatusId;
            request.RespondedAt = DateTime.UtcNow;

            request.Ride.DriverId = driver.Id;
            request.Ride.RideStatusId = acceptedRideStatusId;
            request.Ride.AcceptedAt = DateTime.UtcNow;

            driver.CurrentRideId = request.Ride.Id;
            driver.IsAvailable = false;

            var otherRequests = await _unitOfWork.RideRequests
                .Query()
                .Where(r => r.RideId == request.RideId && r.Id != request.Id)
                .ToListAsync();

            var expiredStatusId = await GetRideRequestStatusId("Expired");

            foreach (var other in otherRequests)
            {
                other.RideRequestStatusId = expiredStatusId;
                other.RespondedAt = DateTime.UtcNow;
            }

            await _unitOfWork.SaveChangesAsync();
            await _notifier.NotifyPassengerRideAcceptedAsync(
                request.Ride.PassengerId,
                request.Ride.Id);
            _responseTracker.SetAccepted(rideRequestId);
        }

        public async Task RejectRideRequestAsync(Guid driverUserId, Guid rideRequestId)
        {
            _logger.LogInformation(
                "User {UserId} attempting to reject ride request {RideRequestId}",
                driverUserId, rideRequestId);

            var driver = await _unitOfWork.Drivers
                .Query()
                .FirstOrDefaultAsync(d => d.UserId == driverUserId);

            if (driver == null)
            {
                _logger.LogWarning(
                    "Driver profile not found for user {UserId}",
                    driverUserId);

                throw new UnauthorizedException("Driver profile not found.");
            }

            var request = await _unitOfWork.RideRequests
                .Query()
                .FirstOrDefaultAsync(r => r.Id == rideRequestId);

            if (request == null)
            {
                _logger.LogWarning(
                    "Ride request {RideRequestId} not found",
                    rideRequestId);

                throw new NotFoundException("Ride request not found.");
            }

            if (request.DriverId != driver.Id)
            {
                _logger.LogWarning(
                    "Driver {DriverId} not authorized to reject ride request {RideRequestId}",
                    driver.Id, rideRequestId);

                throw new UnauthorizedException("Not your ride request.");
            }

            var rejectedStatusId = await GetRideRequestStatusId("Rejected");

            request.RideRequestStatusId = rejectedStatusId;
            request.RespondedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            _responseTracker.SetRejected(rideRequestId);

            _logger.LogInformation(
                "Driver {DriverId} rejected ride request {RideRequestId}",
                driver.Id, rideRequestId);
        }

        private async Task MarkRideAsFailedAsync(Ride ride)
        {
            _logger.LogWarning("Marking ride {RideId} as failed", ride.Id);

            var failedStatusId = await GetRideStatusId("Failed");

            ride.RideStatusId = failedStatusId;
            ride.CompletedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();
        }

        private async Task<List<Driver>> GetNearbyDriversOrderedAsync(Ride ride)
        {
            var drivers = await _unitOfWork.Drivers
                .Query()
                .Include(d => d.DriverVehicle)
                .Where(d =>
                    d.IsOnline &&
                    d.IsAvailable &&
                    d.IsApproved &&
                    d.CurrentLatitude != null &&
                    d.CurrentLongitude != null &&
                    d.DriverVehicle != null &&
                    d.DriverVehicle.VehicleTypeId == ride.VehicleTypeId
                )
             .ToListAsync();

            var driverDistanceTasks = drivers.Select(async d =>
            {
                double distanceKm = await _routeService.GetDistanceAsync(
                    (double)ride.PickupLatitude,
                    (double)ride.PickupLongitude,
                    (double)d.CurrentLatitude!.Value,
                    (double)d.CurrentLongitude!.Value);

                return new { Driver = d, Distance = distanceKm };
            }).ToList();

            var driverDistances = await Task.WhenAll(driverDistanceTasks);

            return driverDistances
                .Where(x => x.Distance <= 2)
                .OrderBy(x => x.Distance)
                .ThenByDescending(x => x.Driver.AverageRating)
                .Select(x => x.Driver)
                .ToList();
        }

        private async Task<Guid> GetRideRequestStatusId(string name)
        {
            var status = await _unitOfWork.RideRequestStatuses
                .Query()
                .FirstOrDefaultAsync(s => s.RideRequestStatusName == name);

            if (status == null)
            {
                _logger.LogError("RideRequestStatus '{StatusName}' not found", name);
                throw new NotFoundException($"RideRequestStatus '{name}' not found.");
            }

            return status.Id;
        }

        private async Task<Guid> GetRideStatusId(string name)
        {
            var status = await _unitOfWork.RideStatuses
                .Query()
                .FirstOrDefaultAsync(s => s.RideStatusName == name);

            if (status == null)
            {
                _logger.LogError("RideStatus '{StatusName}' not found", name);
                throw new NotFoundException($"RideStatus '{name}' not found.");
            }

            return status.Id;
        }
    }
}