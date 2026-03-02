using TaxiBookingSystem.DTOs.Ride;
using TaxiBookingSystem.DTOs.Vehicle;

namespace TaxiBookingSystem.Services.Implementations
{
    public class RideService : IRideService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRideRequestService _rideRequestService;
        private readonly IRouteService _routeService;
        private readonly ILogger<RideService> _logger;
        private readonly IRideNotifier _notifier;

        public RideService(
            IUnitOfWork unitOfWork,
            IRideRequestService rideRequestService,
            IRouteService routeService,
            ILogger<RideService> logger,
            IRideNotifier notifier)
        {
            _unitOfWork = unitOfWork;
            _rideRequestService = rideRequestService;
            _routeService = routeService;
            _logger = logger;
            _notifier = notifier;
        }

        public async Task<RideResponseDto> CreateRideAsync(Guid passengerId, CreateRideDto dto)
        {
            _logger.LogInformation("Passenger {PassengerId} creating a ride from {Pickup} to {Drop}",
                passengerId, dto.PickupLocation, dto.DropLocation);

            if (await _unitOfWork.Rides.HasUnpaidRideAsync(passengerId))
            {
                _logger.LogWarning("Passenger {PassengerId} has unpaid rides, cannot create new ride", passengerId);
                throw new BadRequestException("You have unpaid rides.");
            }

            var vehicleType = await _unitOfWork.VehicleTypes
                .Query()
                .FirstOrDefaultAsync(v => v.Id == dto.VehicleTypeId && v.IsActive);

            if (vehicleType == null)
            {
                _logger.LogWarning("Invalid vehicle type '{VehicleType}' for passenger {PassengerId}", dto.VehicleTypeId, passengerId);
                throw new BadRequestException("Invalid vehicle type.");
            }

            var estimateDto = new EstimateRideDto
            {
                PickupLatitude = dto.PickupLatitude,
                PickupLongitude = dto.PickupLongitude,
                DropLatitude = dto.DropLatitude,
                DropLongitude = dto.DropLongitude
            };

            var estimates = await EstimateFareAsync(estimateDto);
            var vehicleEstimate = estimates.FirstOrDefault(v => v.VehicleTypeId == dto.VehicleTypeId);

            if (vehicleEstimate == null)
            {
                _logger.LogWarning("Fare estimate not found for vehicle type '{VehicleType}'", dto.VehicleTypeId);
                throw new BadRequestException("Invalid vehicle type.");
            }

            var distanceKm = (double)vehicleEstimate.EstimatedDistanceKm;
            var estimatedFare = vehicleEstimate.EstimatedFare;

            const double AVG_SPEED = 30;
            var estimatedDurationMinutes = (int)Math.Ceiling((distanceKm / AVG_SPEED) * 60);

            var requestedStatusId = await GetRideStatusIdAsync("Requested");

            var ride = new Ride
            {
                Id = Guid.NewGuid(),
                PassengerId = passengerId,
                VehicleTypeId = vehicleType.Id,
                PickupLocation = dto.PickupLocation,
                DropLocation = dto.DropLocation,
                PickupLatitude = dto.PickupLatitude,
                PickupLongitude = dto.PickupLongitude,
                DropLatitude = dto.DropLatitude,
                DropLongitude = dto.DropLongitude,
                EstimatedDistanceKm = vehicleEstimate.EstimatedDistanceKm,
                EstimatedDurationMinutes = estimatedDurationMinutes,
                EstimatedFare = estimatedFare,
                RideStatusId = requestedStatusId,
                Pin = GeneratePin(),
                RequestedAt = DateTime.UtcNow
            };

            await _unitOfWork.Rides.AddAsync(ride);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Ride {RideId} created successfully for passenger {PassengerId} with fare {Fare}",
                ride.Id, passengerId, estimatedFare);

            await _rideRequestService.DispatchRideAsync(ride.Id);
            _logger.LogInformation("Ride {RideId} dispatched to drivers", ride.Id);

            return new RideResponseDto
            {
                RideId = ride.Id,
                PickupLocation = ride.PickupLocation,
                DropLocation = ride.DropLocation,
                EstimatedFare = estimatedFare,
                Status = "Requested",
                Pin = ride.Pin
            };
        }

        public async Task StartRideAsync(Guid driverUserId, StartRideDto dto)
        {
            _logger.LogInformation("Driver {DriverId} attempting to start ride {RideId}", driverUserId, dto.RideId);

            var ride = await _unitOfWork.Rides.GetByIdAsync(dto.RideId);
            var driver = await _unitOfWork.Drivers
                .Query()
                .FirstOrDefaultAsync(d => d.UserId == driverUserId);

            if (driver == null)
                throw new UnauthorizedException("Driver profile not found.");

            if (ride == null)
                throw new NotFoundException("Ride not found.");

            if (ride.DriverId != driver.Id)
                throw new UnauthorizedException("Not assigned driver.");

            if (ride.Pin != dto.Pin)
                throw new BadRequestException("Invalid PIN.");

            var startedStatusId = await GetRideStatusIdAsync("Started");
            ride.RideStatusId = startedStatusId;
            ride.StartedAt = DateTime.UtcNow;

            driver.CurrentRideId = ride.Id;
            driver.IsAvailable = false;

            await _unitOfWork.SaveChangesAsync();
            _logger.LogInformation("Ride {RideId} started by driver {DriverId}", dto.RideId, driverUserId);
        }

        public async Task CompleteRideAsync(Guid driverUserId, Guid rideId)
        {
            _logger.LogInformation(
                "Driver {UserId} attempting to complete ride {RideId}",
                driverUserId, rideId);

            var driver = await _unitOfWork.Drivers
                .Query()
                .FirstOrDefaultAsync(d => d.UserId == driverUserId);

            if (driver == null)
                throw new UnauthorizedException("Driver profile not found.");

            var ride = await _unitOfWork.Rides.GetByIdAsync(rideId);

            if (ride == null)
                throw new NotFoundException("Ride not found.");

            if (ride.DriverId != driver.Id)
                throw new UnauthorizedException("Not assigned driver.");

            var startedStatusId = await GetRideStatusIdAsync("Started");

            if (ride.RideStatusId != startedStatusId)
                throw new BadRequestException("Ride is not started.");

            var completedStatusId = await GetRideStatusIdAsync("Completed");

            ride.RideStatusId = completedStatusId;
            ride.CompletedAt = DateTime.UtcNow;

            driver.CurrentRideId = null;
            driver.IsAvailable = true;

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "Ride {RideId} completed by driver {DriverId}",
                rideId, driver.Id);
        }

        public async Task<List<EstimateFareResponseDto>> EstimateFareAsync(EstimateRideDto dto)
        {
            _logger.LogInformation("Estimating fare from ({PickupLat},{PickupLng}) to ({DropLat},{DropLng})",
                dto.PickupLatitude, dto.PickupLongitude, dto.DropLatitude, dto.DropLongitude);

            var vehicleTypes = await _unitOfWork.VehicleTypes
                .Query()
                .Where(v => v.IsActive)
                .ToListAsync();

            if (!vehicleTypes.Any())
            {
                _logger.LogWarning("No active vehicle types available for fare estimation");
                throw new NotFoundException("No vehicle types available.");
            }

            var distanceKm = await _routeService.GetDistanceAsync(
                (double)dto.PickupLatitude,
                (double)dto.PickupLongitude,
                (double)dto.DropLatitude,
                (double)dto.DropLongitude);

            decimal distanceDecimal = (decimal)distanceKm;

            var estimates = vehicleTypes.Select(vehicle => new EstimateFareResponseDto
            {
                VehicleTypeId = vehicle.Id,
                VehicleTypeName = vehicle.Name,
                EstimatedDistanceKm = distanceDecimal,
                EstimatedFare = vehicle.BaseFare + (vehicle.PerKmRate * distanceDecimal)
            }).ToList();

            _logger.LogInformation("Fare estimation completed for {Count} vehicle types", estimates.Count);

            return estimates;
        }

        public async Task PayRideAsync(Guid passengerId, Guid rideId)
        {
            _logger.LogInformation("Passenger {PassengerId} attempting to pay ride {RideId}", passengerId, rideId);

            var ride = await _unitOfWork.Rides
                .Query()
                .Include(r => r.RideStatus)
                .FirstOrDefaultAsync(r => r.Id == rideId);

            if (ride == null)
            {
                _logger.LogWarning("Ride {RideId} not found for payment", rideId);
                throw new NotFoundException("Ride not found.");
            }

            if (ride.PassengerId != passengerId)
                throw new UnauthorizedException("Not your ride.");

            if (ride.IsPaid)
                throw new BadRequestException("Ride already paid.");

            var completedStatusId = await GetRideStatusIdAsync("Completed");
            var cancelledStatusId = await GetRideStatusIdAsync("Cancelled");

            if (ride.RideStatusId != completedStatusId &&
                ride.RideStatusId != cancelledStatusId)
            {
                throw new BadRequestException("Ride not eligible for payment.");
            }

            ride.IsPaid = true;
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Ride {RideId} successfully paid by passenger {PassengerId}", rideId, passengerId);
        }

        public async Task CancelRideAsync(Guid userId, CancelRideDto dto)
        {
            _logger.LogInformation("User {UserId} attempting to cancel ride {RideId}", userId, dto.RideId);

            var ride = await _unitOfWork.Rides
                .Query()
                .Include(r => r.Driver)
                .Include(r => r.RideStatus)
                .Include(r => r.CancellationReason)
                .FirstOrDefaultAsync(r => r.Id == dto.RideId);

            if (ride == null)
            {
                _logger.LogWarning("Ride {RideId} not found for cancellation", dto.RideId);
                throw new NotFoundException("Ride not found.");
            }

            var completedStatusId = await GetRideStatusIdAsync("Completed");
            var startedStatusId = await GetRideStatusIdAsync("Started");

            if (ride.RideStatusId == completedStatusId || ride.RideStatusId == startedStatusId)
                throw new BadRequestException("Ride cannot be cancelled.");

            bool isPassenger = ride.PassengerId == userId;

            var driver = await _unitOfWork.Drivers
                .Query()
                .FirstOrDefaultAsync(d => d.UserId == userId);

            bool isAssignedDriver = driver != null && ride.DriverId == driver.Id;

            if (!isPassenger && !isAssignedDriver)
                throw new UnauthorizedException("Not authorized to cancel.");

            var reason = await _unitOfWork.CancellationReasons.GetByIdAsync(dto.CancellationReasonId);
            if (reason == null)
                throw new BadRequestException("Invalid cancellation reason.");

            var cancelledStatusId = await GetRideStatusIdAsync("Cancelled");
            var acceptedStatusId = await GetRideStatusIdAsync("Accepted");

            if (ride.RideStatusId == acceptedStatusId && isPassenger)
            {
                ride.CancellationFee = ride.EstimatedFare * 0.05m;
                ride.IsPaid = false;
            }

            ride.RideStatusId = cancelledStatusId;
            ride.CancellationReasonId = reason.Id;
            ride.CancelledAt = DateTime.UtcNow;

            if (ride.Driver != null)
            {
                ride.Driver.CurrentRideId = null;
                ride.Driver.IsAvailable = true;
            }

            await _unitOfWork.SaveChangesAsync();
            await _notifier.NotifyPassengerRideCancelledAsync(
                ride.PassengerId,
                ride.Id);

            _logger.LogInformation("Ride {RideId} cancelled by user {UserId} for reason '{Reason}'",
                dto.RideId, userId, reason.ReasonText);
        }

        public async Task<List<CancellationReasonDto>> GetCancellationReasonsAsync()
        {
            var reasons = await _unitOfWork.CancellationReasons
                .Query()
                .Select(r => new CancellationReasonDto
                {
                    Id = r.Id,
                    ReasonText = r.ReasonText
                })
                .ToListAsync();

            return reasons;
        }

        public async Task<List<RideDetailsDto>> GetPassengerRidesAsync(Guid userId)
        {
            _logger.LogInformation("Fetching rides for passenger {PassengerId}", userId);

            var rides = await _unitOfWork.Rides
                .Query()
                .Include(r => r.RideStatus)
                .Include(r => r.Driver)
                    .ThenInclude(d => d.User)
                .Where(r => r.PassengerId == userId)
                .OrderByDescending(r => r.RequestedAt)
                .ToListAsync();

            _logger.LogInformation("{Count} rides found for passenger {PassengerId}", rides.Count, userId);

            return rides.Select(r => new RideDetailsDto
            {
                RideId = r.Id,
                PickupLocation = r.PickupLocation,
                DropLocation = r.DropLocation,
                EstimatedFare = r.EstimatedFare,
                Status = r.RideStatus.RideStatusName,
                DriverName = r.Driver != null ? r.Driver.User.FullName : "NA",
            }).ToList();
        }

        public async Task<List<RideDetailsDto>> GetDriverRidesAsync(Guid userId)
        {
            _logger.LogInformation("Fetching rides for driver {DriverId}", userId);

            var rides = await _unitOfWork.Rides
                .Query()
                .Include(r => r.RideStatus)
                .Include(r => r.Driver)
                    .ThenInclude(d => d.User)
                .Where(r => r.Driver.UserId == userId)
                .OrderByDescending(r => r.RequestedAt)
                .ToListAsync();

            _logger.LogInformation("{Count} rides found for driver {DriverId}", rides.Count, userId);

            return rides.Select(ride => new RideDetailsDto
            {
                RideId = ride.Id,
                Status = ride.RideStatus?.RideStatusName,
                PickupLocation = ride.PickupLocation,
                DropLocation = ride.DropLocation,
                EstimatedFare = ride.EstimatedFare,
                DriverName = ride.Driver?.User?.FullName ?? "NA",
                DriverPhone = ride.Driver?.User?.PhoneNumber ?? "NA",
                VehicleModel = ride.Driver?.DriverVehicle?.VehicleModel ?? "NA",
                VehicleColor = ride.Driver?.DriverVehicle?.Color ?? "NA",
                VehicleNumber = ride.Driver?.DriverVehicle?.VehicleNumber ?? "NA",
                PassengerName = ride.Passenger?.FullName,
                PassengerPhone = ride.Passenger?.PhoneNumber,
                Pin = ride.Pin,
                IsPaid = ride.IsPaid
            }).ToList();
        }

        public async Task<RideDetailsDto?> GetActiveRideForPassengerAsync(Guid passengerId)
        {
            var ride = await _unitOfWork.Rides
                .Query()
                .Include(r => r.RideStatus)
                .Where(r => r.PassengerId == passengerId &&
                       !r.IsPaid &&
                       r.RideStatus.RideStatusName != "Failed")
                .OrderByDescending(r => r.RequestedAt)
                .FirstOrDefaultAsync();

            if (ride == null)
                return null;

            return await GetRideDetailsAsync(ride.Id);
        }

        public async Task<RideDetailsDto?> GetActiveRideForDriverAsync(Guid driverUserId)
        {
            var driver = await _unitOfWork.Drivers
                .Query()
                .Include(d => d.CurrentRide)
                    .ThenInclude(r => r.RideStatus)
                .FirstOrDefaultAsync(d => d.UserId == driverUserId);

            if (driver?.CurrentRide == null)
                return null;

            return await GetRideDetailsAsync(driver.CurrentRide.Id);
        }

        public async Task<RideDetailsDto> GetRideDetailsAsync(Guid rideId)
        {
            _logger.LogInformation("Fetching ride details for ride {RideId}", rideId);

            var ride = await _unitOfWork.Rides
                .Query()
                .Include(r => r.RideStatus)
                .Include(r => r.Driver)
                    .ThenInclude(d => d.User)
                .Include(r => r.Driver)
                    .ThenInclude(d => d.DriverVehicle)
                .Include(r => r.Passenger)
                .FirstOrDefaultAsync(r => r.Id == rideId);

            if (ride == null)
            {
                _logger.LogWarning("Ride {RideId} not found", rideId);
                throw new NotFoundException("Ride not found.");
            }

            _logger.LogInformation("Ride details retrieved successfully for ride {RideId}", rideId);

            return new RideDetailsDto
            {
                RideId = ride.Id,
                Status = ride.RideStatus?.RideStatusName,
                PickupLocation = ride.PickupLocation,
                DropLocation = ride.DropLocation,
                EstimatedFare = ride.EstimatedFare,
                DriverName = ride.Driver?.User?.FullName ?? "NA",
                DriverPhone = ride.Driver?.User?.PhoneNumber ?? "NA",
                VehicleModel = ride.Driver?.DriverVehicle?.VehicleModel ?? "NA",
                VehicleColor = ride.Driver?.DriverVehicle?.Color ?? "NA",
                VehicleNumber = ride.Driver?.DriverVehicle?.VehicleNumber ?? "NA",
                PassengerName = ride.Passenger?.FullName,
                PassengerPhone = ride.Passenger?.PhoneNumber,
                Pin = ride.Pin,
                IsPaid = ride.IsPaid
            };
        }

        public async Task<List<RideDetailsDto>> GetAllRidesAsync()
        {
            _logger.LogInformation("Fetching all rides");

            var rides = await _unitOfWork.Rides
                .Query()
                .Include(r => r.RideStatus)
                .Include(r => r.Driver)
                    .ThenInclude(d => d.User)
                .Include(r => r.Passenger)
                .ToListAsync();

            _logger.LogInformation("{Count} rides retrieved", rides.Count);

            return rides.Select(ride => new RideDetailsDto
            {
                RideId = ride.Id,
                Status = ride.RideStatus?.RideStatusName,
                PickupLocation = ride.PickupLocation,
                DropLocation = ride.DropLocation,
                EstimatedFare = ride.EstimatedFare,
                DriverName = ride.Driver?.User?.FullName ?? "NA",
                DriverPhone = ride.Driver?.User?.PhoneNumber ?? "NA",
                VehicleModel = ride.Driver?.DriverVehicle?.VehicleModel ?? "NA",
                VehicleColor = ride.Driver?.DriverVehicle?.Color ?? "NA",
                VehicleNumber = ride.Driver?.DriverVehicle?.VehicleNumber ?? "NA",
                PassengerName = ride.Passenger?.FullName,
                PassengerPhone = ride.Passenger?.PhoneNumber,
                Pin = ride.Pin,
                IsPaid = ride.IsPaid
            }).ToList();
        }

        public async Task<List<VehicleTypeDto>> GetVehicleTypesAsync()
        {
            _logger.LogInformation("Fetching active vehicle types");

            var vehicleTypes = await _unitOfWork.VehicleTypes
                .Query()
                .Where(v => v.IsActive)
                .Select(v => new VehicleTypeDto
                {
                    Id = v.Id,
                    Name = v.Name
                })
                .ToListAsync();

            _logger.LogInformation("{Count} active vehicle types retrieved", vehicleTypes.Count);

            return vehicleTypes;
        }

        private async Task<Guid> GetRideStatusIdAsync(string name)
        {
            var status = await _unitOfWork.RideStatuses
                .Query()
                .FirstOrDefaultAsync(x => x.RideStatusName == name);

            if (status == null)
                throw new NotFoundException($"RideStatus '{name}' not found.");

            return status.Id;
        }

        private string GeneratePin()
        {
            return Random.Shared.Next(1000, 9999).ToString();
        }
    }
}