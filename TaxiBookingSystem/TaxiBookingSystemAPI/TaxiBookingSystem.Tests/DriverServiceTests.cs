using Xunit;
using Moq;
using MockQueryable.Moq;
using Microsoft.Extensions.Logging;
using TaxiBookingSystem.Services.Implementations;
using TaxiBookingSystem.Services.Exceptions;
using TaxiBookingSystem.Models.Entities;
using TaxiBookingSystem.DTOs.Driver;
using TaxiBookingSystem.Data.UnitOfWork.Interfaces;

namespace TaxiBookingSystem.Tests
{
    public class DriverServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ILogger<DriverService>> _loggerMock;
        private readonly DriverService _driverService;

        public DriverServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _loggerMock = new Mock<ILogger<DriverService>>();

            _driverService = new DriverService(
                _unitOfWorkMock.Object,
                _loggerMock.Object
            );
        }

        [Fact]
        public async Task RegisterDriverAsync_DriverAlreadyExists_ShouldThrowConflictException()
        {
            var userId = Guid.NewGuid();

            _unitOfWorkMock
                .Setup(x => x.Drivers.GetByUserIdAsync(userId))
                .ReturnsAsync(new Driver());

            await Assert.ThrowsAsync<ConflictException>(() =>
                _driverService.RegisterDriverAsync(userId, new RegisterDriverDto()));
        }

        [Fact]
        public async Task RegisterDriverAsync_InvalidVehicleType_ShouldThrowNotFoundException()
        {
            var userId = Guid.NewGuid();

            var dto = new RegisterDriverDto
            {
                VehicleTypeId = "Bike"
            };

            _unitOfWorkMock
                .Setup(x => x.Drivers.GetByUserIdAsync(userId))
                .ReturnsAsync((Driver)null);

            var vehicleTypes = new List<VehicleType>()
                .AsQueryable()
                .BuildMock();

            _unitOfWorkMock
                .Setup(x => x.VehicleTypes.Query())
                .Returns(vehicleTypes);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _driverService.RegisterDriverAsync(userId, dto));
        }

        [Fact]
        public async Task RegisterDriverAsync_ValidRequest_ShouldCreateDriver()
        {
            var userId = Guid.NewGuid();

            var dto = new RegisterDriverDto
            {
                LicenseNumber = "LIC123",
                VehicleNumber = "TN01AB1234",
                VehicleModel = "Swift",
                Color = "White",
                VehicleTypeId = "Car"
            };

            var vehicleType = new VehicleType
            {
                Id = Guid.NewGuid(),
                Name = "Car",
                IsActive = true
            };

            _unitOfWorkMock
                .Setup(x => x.Drivers.GetByUserIdAsync(userId))
                .ReturnsAsync((Driver)null);

            var vehicleTypes = new List<VehicleType> { vehicleType }
                .AsQueryable()
                .BuildMock();

            _unitOfWorkMock
                .Setup(x => x.VehicleTypes.Query())
                .Returns(vehicleTypes);

            await _driverService.RegisterDriverAsync(userId, dto);

            _unitOfWorkMock.Verify(x => x.Drivers.AddAsync(It.IsAny<Driver>()), Times.Once);
            _unitOfWorkMock.Verify(x => x.DriverVehicles.AddAsync(It.IsAny<DriverVehicle>()), Times.Once);
            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task ApproveDriverAsync_DriverNotFound_ShouldThrowNotFoundException()
        {
            var driverId = Guid.NewGuid();

            _unitOfWorkMock
                .Setup(x => x.Drivers.GetByIdAsync(driverId))
                .ReturnsAsync((Driver)null);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _driverService.ApproveDriverAsync(driverId));
        }

        [Fact]
        public async Task ApproveDriverAsync_ValidDriver_ShouldApproveDriver()
        {
            var driver = new Driver
            {
                Id = Guid.NewGuid(),
                IsApproved = false
            };

            _unitOfWorkMock
                .Setup(x => x.Drivers.GetByIdAsync(driver.Id))
                .ReturnsAsync(driver);

            await _driverService.ApproveDriverAsync(driver.Id);

            Assert.True(driver.IsApproved);

            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
        }


        [Fact]
        public async Task GoOnlineAsync_DriverNotFound_ShouldThrowNotFoundException()
        {
            var userId = Guid.NewGuid();

            _unitOfWorkMock
                .Setup(x => x.Drivers.GetByUserIdAsync(userId))
                .ReturnsAsync((Driver)null);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _driverService.GoOnlineAsync(userId, new GoOnlineDto()));
        }

        [Fact]
        public async Task GoOnlineAsync_DriverNotApproved_ShouldThrowBadRequestException()
        {
            var userId = Guid.NewGuid();

            var driver = new Driver
            {
                IsApproved = false
            };

            _unitOfWorkMock
                .Setup(x => x.Drivers.GetByUserIdAsync(userId))
                .ReturnsAsync(driver);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                _driverService.GoOnlineAsync(userId, new GoOnlineDto()));
        }

        [Fact]
        public async Task GoOnlineAsync_ValidRequest_ShouldSetDriverOnline()
        {
            var userId = Guid.NewGuid();

            var driver = new Driver
            {
                Id = Guid.NewGuid(),
                IsApproved = true
            };

            var dto = new GoOnlineDto
            {
                Latitude = 10,
                Longitude = 20
            };

            _unitOfWorkMock
                .Setup(x => x.Drivers.GetByUserIdAsync(userId))
                .ReturnsAsync(driver);

            await _driverService.GoOnlineAsync(userId, dto);

            Assert.True(driver.IsOnline);
            Assert.True(driver.IsAvailable);

            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task GoOfflineAsync_DriverNotFound_ShouldThrowNotFoundException()
        {
            var userId = Guid.NewGuid();

            _unitOfWorkMock
                .Setup(x => x.Drivers.GetByUserIdAsync(userId))
                .ReturnsAsync((Driver)null);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _driverService.GoOfflineAsync(userId));
        }

        [Fact]
        public async Task GoOfflineAsync_DriverOnRide_ShouldThrowBadRequestException()
        {
            var userId = Guid.NewGuid();

            var driver = new Driver
            {
                CurrentRideId = Guid.NewGuid()
            };

            _unitOfWorkMock
                .Setup(x => x.Drivers.GetByUserIdAsync(userId))
                .ReturnsAsync(driver);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                _driverService.GoOfflineAsync(userId));
        }

        [Fact]
        public async Task UpdateLocationAsync_DriverNotFound_ShouldThrowNotFoundException()
        {
            var userId = Guid.NewGuid();

            _unitOfWorkMock
                .Setup(x => x.Drivers.GetByUserIdAsync(userId))
                .ReturnsAsync((Driver)null);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _driverService.UpdateLocationAsync(userId, new UpdateDriverLocationDto()));
        }

        [Fact]
        public async Task GetDriverProfileAsync_DriverNotFound_ShouldThrowNotFoundException()
        {
            var userId = Guid.NewGuid();

            _unitOfWorkMock
                .Setup(x => x.Drivers.GetByUserIdAsync(userId))
                .ReturnsAsync((Driver)null);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _driverService.GetDriverProfileAsync(userId));
        }

        [Fact]
        public async Task DiscardDriverAsync_DriverNotFound_ShouldThrowNotFoundException()
        {
            var driverId = Guid.NewGuid();

            _unitOfWorkMock
                .Setup(x => x.Drivers.GetByIdAsync(driverId))
                .ReturnsAsync((Driver)null);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _driverService.DiscardDriverAsync(driverId));
        }

        [Fact]
        public async Task DiscardDriverAsync_ValidDriver_ShouldSoftDelete()
        {
            var driver = new Driver
            {
                Id = Guid.NewGuid(),
                IsDeleted = false
            };

            _unitOfWorkMock
                .Setup(x => x.Drivers.GetByIdAsync(driver.Id))
                .ReturnsAsync(driver);

            await _driverService.DiscardDriverAsync(driver.Id);

            Assert.True(driver.IsDeleted);
            Assert.False(driver.IsOnline);
            Assert.False(driver.IsAvailable);

            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

    }
}