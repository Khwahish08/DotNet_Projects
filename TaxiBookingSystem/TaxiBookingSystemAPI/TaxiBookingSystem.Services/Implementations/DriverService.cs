using TaxiBookingSystem.DTOs.Driver;

namespace TaxiBookingSystem.Services.Implementations
{
    public class DriverService : IDriverService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DriverService> _logger;

        public DriverService(IUnitOfWork unitOfWork, ILogger<DriverService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task RegisterDriverAsync(Guid userId, RegisterDriverDto dto)
        {
            _logger.LogInformation("Attempting to register driver for user {UserId}", userId);

            var existing = await _unitOfWork.Drivers.GetByUserIdAsync(userId);
            if (existing != null)
            {
                _logger.LogWarning("Driver registration failed. User {UserId} already registered as driver", userId);
                throw new ConflictException("Driver already registered.");
            }

            var vehicleType = await _unitOfWork.VehicleTypes
                .Query()
                .FirstOrDefaultAsync(v => v.Name == dto.VehicleTypeId && v.IsActive);

            if (vehicleType == null)
            {
                _logger.LogWarning(
                    "Driver registration failed. Invalid vehicle type '{VehicleType}' for user {UserId}",
                    dto.VehicleTypeId,
                    userId);
                throw new NotFoundException("Invalid vehicle type.");
            }

            var driver = new Driver
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                LicenseNumber = dto.LicenseNumber,
                IsApproved = false,
                IsOnline = false,
                IsAvailable = false
            };

            await _unitOfWork.Drivers.AddAsync(driver);

            var vehicle = new DriverVehicle
            {
                Id = Guid.NewGuid(),
                DriverId = driver.Id,
                VehicleTypeId = vehicleType.Id,
                VehicleNumber = dto.VehicleNumber,
                VehicleModel = dto.VehicleModel,
                Color = dto.Color
            };

            await _unitOfWork.DriverVehicles.AddAsync(vehicle);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "Driver {DriverId} registered successfully for user {UserId}",
                driver.Id,
                userId);
        }

        public async Task ApproveDriverAsync(Guid driverId)
        {
            _logger.LogInformation("Attempting to approve driver {DriverId}", driverId);

            var driver = await _unitOfWork.Drivers.GetByIdAsync(driverId);
            if (driver == null)
            {
                _logger.LogWarning("Driver approval failed. Driver {DriverId} not found", driverId);
                throw new NotFoundException("Driver not found.");
            }

            driver.IsApproved = true;
            _unitOfWork.Drivers.Update(driver);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Driver {DriverId} approved successfully", driverId);
        }

        public async Task ToggleOnlineAsync(Guid userId, bool isOnline)
        {
            _logger.LogInformation(
                "Driver {UserId} attempting to change online status to {IsOnline}",
                userId,
                isOnline);

            var driver = await _unitOfWork.Drivers.GetByUserIdAsync(userId);
            if (driver == null)
            {
                _logger.LogWarning("Toggle online failed. Driver for user {UserId} not found", userId);
                throw new NotFoundException("Driver not found.");
            }

            if (!driver.IsApproved)
            {
                _logger.LogWarning("Toggle online denied. Driver {DriverId} not approved", driver.Id);
                throw new BadRequestException("Driver not approved.");
            }

            if (driver.CurrentRideId != null)
            {
                _logger.LogWarning(
                    "Toggle online denied. Driver {DriverId} has active ride {RideId}",
                    driver.Id,
                    driver.CurrentRideId);
                throw new BadRequestException("Cannot change online status during active ride.");
            }

            driver.IsOnline = isOnline;
            driver.IsAvailable = isOnline;
            _unitOfWork.Drivers.Update(driver);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "Driver {DriverId} online status changed to {IsOnline}",
                driver.Id,
                isOnline);
        }

        public async Task GoOnlineAsync(Guid userId, GoOnlineDto dto)
        {
            _logger.LogInformation("Driver {UserId} attempting to go online", userId);

            var driver = await _unitOfWork.Drivers.GetByUserIdAsync(userId);
            if (driver == null)
            {
                _logger.LogWarning("GoOnline failed. Driver for user {UserId} not found", userId);
                throw new NotFoundException("Driver not found.");
            }

            if (!driver.IsApproved)
            {
                _logger.LogWarning("GoOnline denied. Driver {DriverId} not approved", driver.Id);
                throw new BadRequestException("Driver not approved.");
            }

            if (driver.CurrentRideId != null)
            {
                _logger.LogWarning(
                    "GoOnline denied. Driver {DriverId} already on ride {RideId}",
                    driver.Id,
                    driver.CurrentRideId);
                throw new BadRequestException("Driver already on ride.");
            }

            driver.IsOnline = true;
            driver.IsAvailable = true;
            driver.CurrentLatitude = dto.Latitude;
            driver.CurrentLongitude = dto.Longitude;
            driver.LocationLastUpdated = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "Driver {DriverId} is now online at location {Latitude},{Longitude}",
                driver.Id,
                dto.Latitude,
                dto.Longitude);
        }

        public async Task UpdateLocationAsync(Guid userId, UpdateDriverLocationDto dto)
        {
            _logger.LogInformation("Driver {UserId} attempting to update location", userId);

            var driver = await _unitOfWork.Drivers.GetByUserIdAsync(userId);
            if (driver == null)
            {
                _logger.LogWarning("UpdateLocation failed. Driver for user {UserId} not found", userId);
                throw new NotFoundException("Driver not found.");
            }

            if (driver.CurrentRideId != null)
            {
                _logger.LogWarning(
                    "UpdateLocation denied. Driver {DriverId} has active ride {RideId}",
                    driver.Id,
                    driver.CurrentRideId);
                throw new BadRequestException("Cannot update location during active ride.");
            }

            driver.CurrentLatitude = dto.Latitude;
            driver.CurrentLongitude = dto.Longitude;
            driver.LocationLastUpdated = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "Driver {DriverId} location updated to {Latitude},{Longitude}",
                driver.Id,
                dto.Latitude,
                dto.Longitude);
        }

        public async Task<DriverResponseDto> GetDriverProfileAsync(Guid userId)
        {
            _logger.LogInformation("Fetching driver profile for user {UserId}", userId);

            var driver = await _unitOfWork.Drivers.GetByUserIdAsync(userId);
            if (driver == null)
            {
                _logger.LogWarning("Driver profile not found for user {UserId}", userId);
                throw new NotFoundException("Driver not found.");
            }

            _logger.LogInformation("Driver profile retrieved for driver {DriverId}", driver.Id);

            return new DriverResponseDto
            {
                DriverId = driver.Id,
                FullName = driver.User.FullName,
                Email = driver.User.Email,
                PhoneNumber = driver.User.PhoneNumber,
                AverageRating = driver.AverageRating,
                IsOnline = driver.IsOnline,
                IsAvailable = driver.IsAvailable,
                IsApproved = driver.IsApproved
            };
        }

        public async Task<List<DriverDetailsDto>> GetPendingDriversAsync()
        {
            _logger.LogInformation("Fetching pending drivers list");

            var drivers = await _unitOfWork.Drivers.GetPendingApprovalAsync();

            _logger.LogInformation("Retrieved {Count} pending drivers", drivers.Count);

            return drivers.Select(d => new DriverDetailsDto
            {
                DriverId = d.Id,
                FullName = d.User.FullName,
                Email = d.User.Email,
                PhoneNumber = d.User.PhoneNumber,
                LicenseNumber = d.LicenseNumber,
                VehicleNumber = d.DriverVehicle?.VehicleNumber ?? "",
                VehicleModel = d.DriverVehicle?.VehicleModel ?? "",
                Color = d.DriverVehicle?.Color ?? ""
            }).ToList();
        }

        public async Task<List<DriverDetailsDto>> GetApprovedDriversAsync()
        {
            _logger.LogInformation("Fetching approved drivers list");

            var drivers = await _unitOfWork.Drivers.GetApprovedDriversAsync();

            _logger.LogInformation("Retrieved {Count} approved drivers", drivers.Count);

            return drivers.Select(d => new DriverDetailsDto
            {
                DriverId = d.Id,
                FullName = d.User.FullName,
                Email = d.User.Email,
                PhoneNumber = d.User.PhoneNumber,
                LicenseNumber = d.LicenseNumber,
                VehicleNumber = d.DriverVehicle?.VehicleNumber ?? "",
                VehicleModel = d.DriverVehicle?.VehicleModel ?? "",
                Color = d.DriverVehicle?.Color ?? ""
            }).ToList();
        }

        public async Task UpdateDriverAsync(Guid driverId)
        {
            var driver = await _unitOfWork.Drivers.GetByIdAsync(driverId);
            if(driver.IsApproved)
                throw new BadRequestException("Driver already approved and cannot be rejected.");
            

        }

        public async Task DiscardDriverAsync(Guid driverId)
        {
            _logger.LogInformation("Attempting to discard driver {DriverId}", driverId);

            var driver = await _unitOfWork.Drivers.GetByIdAsync(driverId);

            if (driver == null || driver.IsDeleted)
            {
                _logger.LogWarning("Discard failed. Driver {DriverId} not found or already deleted", driverId);
                throw new NotFoundException("Driver not found.");
            }

            driver.IsDeleted = true;
            driver.IsOnline = false;
            driver.IsAvailable = false;

            await _unitOfWork.SaveChangesAsync();

            _logger.LogWarning("Driver {DriverId} was discarded (soft deleted)", driverId);
        }
    }
}