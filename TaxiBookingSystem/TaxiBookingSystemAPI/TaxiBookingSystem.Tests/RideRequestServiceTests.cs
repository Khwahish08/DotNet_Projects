using Microsoft.Extensions.Logging;
using MockQueryable.Moq;
using Moq;
using TaxiBookingSystem.Data.UnitOfWork.Interfaces;
using TaxiBookingSystem.DTOs.RideRequest;
using TaxiBookingSystem.Models.Entities;
using TaxiBookingSystem.Services.Exceptions;
using TaxiBookingSystem.Services.Implementations;
using TaxiBookingSystem.Services.Interfaces;
using Xunit;

namespace TaxiBookingSystem.Tests
{

    public class RideRequestServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
        private readonly Mock<IRideNotifier> _notifierMock = new();
        private readonly Mock<IRideResponseTracker> _responseTrackerMock = new();
        private readonly Mock<IRouteService> _routeServiceMock = new();
        private readonly Mock<ILogger<RideRequestService>> _loggerMock = new();

        private readonly RideRequestService _service;

        public RideRequestServiceTests()
        {
            _service = new RideRequestService(
                _unitOfWorkMock.Object,
                _notifierMock.Object,
                _responseTrackerMock.Object,
                _routeServiceMock.Object,
                _loggerMock.Object);

            _unitOfWorkMock
            .Setup(x => x.RideRequests.AddAsync(It.IsAny<RideRequest>()))
            .Callback<RideRequest>(r => r.Id = Guid.NewGuid())
            .Returns(Task.CompletedTask);

            _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);
        }

        [Fact]
        public async Task DispatchRideAsync_ShouldThrowNotFound_WhenRideDoesNotExist()
        {
            var rideId = Guid.NewGuid();

            var rides = new List<Ride>().AsQueryable().BuildMock();
            _unitOfWorkMock.Setup(x => x.Rides.Query()).Returns(rides);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _service.DispatchRideAsync(rideId));
        }

        [Fact]
        public async Task DispatchRideAsync_ShouldMarkRideFailed_WhenNoDriversFound()
        {
            var ride = CreateRide();

            var rides = new List<Ride> { ride }.AsQueryable().BuildMock();
            var drivers = new List<Driver>().AsQueryable().BuildMock();

            var rideStatuses = new List<RideStatus>
        {
            new RideStatus { Id = Guid.NewGuid(), RideStatusName = "Failed" }
        }.AsQueryable().BuildMock();

            _unitOfWorkMock.Setup(x => x.Rides.Query()).Returns(rides);
            _unitOfWorkMock.Setup(x => x.Drivers.Query()).Returns(drivers);
            _unitOfWorkMock.Setup(x => x.RideStatuses.Query()).Returns(rideStatuses);

            await _service.DispatchRideAsync(ride.Id);

            _notifierMock.Verify(x =>
                x.NotifyPassengerRideFailedAsync(ride.PassengerId, ride.Id),
                Times.Once);
        }

        [Fact]
        public async Task DispatchRideAsync_ShouldStopDispatch_WhenDriverAccepts()
        {
            var ride = CreateRide();
            var driver = CreateDriver(ride.VehicleTypeId);

            SetupRideAndDriver(ride, driver);

            _routeServiceMock
                .Setup(x => x.GetDistanceAsync(It.IsAny<double>(), It.IsAny<double>(),
                                               It.IsAny<double>(), It.IsAny<double>()))
                .ReturnsAsync(1);

            _responseTrackerMock
                .Setup(x => x.WaitForResponseAsync(It.IsAny<Guid>(), 120))
                .ReturnsAsync(true);

            var pendingStatus = new RideRequestStatus
            {
                Id = Guid.NewGuid(),
                RideRequestStatusName = "Pending"
            };

            _unitOfWorkMock
                .Setup(x => x.RideRequestStatuses.Query())
                .Returns(new List<RideRequestStatus> { pendingStatus }.AsQueryable().BuildMock());

            await _service.DispatchRideAsync(ride.Id);

            _notifierMock.Verify(x =>
                x.SendRideRequestAsync(driver.UserId, It.IsAny<RideRequestNotificationDto>()),
                Times.Once);
        }

        [Fact]
        public async Task DispatchRideAsync_ShouldExpireRequest_WhenDriverDoesNotAccept()
        {
            var ride = CreateRide();
            var driver = CreateDriver(ride.VehicleTypeId);

            SetupRideAndDriver(ride, driver);

            _routeServiceMock
                .Setup(x => x.GetDistanceAsync(It.IsAny<double>(), It.IsAny<double>(),
                                               It.IsAny<double>(), It.IsAny<double>()))
                .ReturnsAsync(1);

            _responseTrackerMock
                .Setup(x => x.WaitForResponseAsync(It.IsAny<Guid>(), 120))
                .ReturnsAsync(false);

            var rideRequestStatuses = new List<RideRequestStatus>
    {
        new RideRequestStatus { Id = Guid.NewGuid(), RideRequestStatusName = "Pending" },
        new RideRequestStatus { Id = Guid.NewGuid(), RideRequestStatusName = "Expired" }
    }.AsQueryable().BuildMock();

            var rideStatuses = new List<RideStatus>
    {
        new RideStatus { Id = Guid.NewGuid(), RideStatusName = "Failed" }
    }.AsQueryable().BuildMock();

            _unitOfWorkMock.Setup(x => x.RideRequestStatuses.Query()).Returns(rideRequestStatuses);
            _unitOfWorkMock.Setup(x => x.RideStatuses.Query()).Returns(rideStatuses);

            await _service.DispatchRideAsync(ride.Id);

            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.AtLeastOnce);
        }



        [Fact]
        public async Task AcceptRideRequestAsync_ShouldThrowUnauthorized_WhenDriverNotFound()
        {
            var userId = Guid.NewGuid();
            var rideRequestId = Guid.NewGuid();

            _unitOfWorkMock.Setup(x => x.Drivers.Query())
                .Returns(new List<Driver>().AsQueryable().BuildMock());

            await Assert.ThrowsAsync<UnauthorizedException>(() =>
                _service.AcceptRideRequestAsync(userId, rideRequestId));
        }

        [Fact]
        public async Task AcceptRideRequestAsync_ShouldThrowBadRequest_WhenDriverNotAvailable()
        {
            var driver = new Driver
            {
                Id = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                IsAvailable = false
            };

            _unitOfWorkMock.Setup(x => x.Drivers.Query())
                .Returns(new List<Driver> { driver }.AsQueryable().BuildMock());

            await Assert.ThrowsAsync<BadRequestException>(() =>
                _service.AcceptRideRequestAsync(driver.UserId, Guid.NewGuid()));
        }

        [Fact]
        public async Task AcceptRideRequestAsync_ShouldThrowNotFound_WhenRequestMissing()
        {
            var driver = new Driver
            {
                Id = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                IsAvailable = true
            };

            _unitOfWorkMock.Setup(x => x.Drivers.Query())
                .Returns(new List<Driver> { driver }.AsQueryable().BuildMock());

            _unitOfWorkMock.Setup(x => x.RideRequests.Query())
                .Returns(new List<RideRequest>().AsQueryable().BuildMock());

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _service.AcceptRideRequestAsync(driver.UserId, Guid.NewGuid()));
        }


        [Fact]
        public async Task RejectRideRequestAsync_ShouldRejectRequestSuccessfully()
        {
            var driver = new Driver
            {
                Id = Guid.NewGuid(),
                UserId = Guid.NewGuid()
            };

            var request = new RideRequest
            {
                Id = Guid.NewGuid(),
                DriverId = driver.Id
            };

            var statuses = new List<RideRequestStatus>
        {
            new RideRequestStatus
            {
                Id = Guid.NewGuid(),
                RideRequestStatusName = "Rejected"
            }
        }.AsQueryable().BuildMock();

            _unitOfWorkMock.Setup(x => x.Drivers.Query())
                .Returns(new List<Driver> { driver }.AsQueryable().BuildMock());

            _unitOfWorkMock.Setup(x => x.RideRequests.Query())
                .Returns(new List<RideRequest> { request }.AsQueryable().BuildMock());

            _unitOfWorkMock.Setup(x => x.RideRequestStatuses.Query())
                .Returns(statuses);

            await _service.RejectRideRequestAsync(driver.UserId, request.Id);

            _responseTrackerMock.Verify(x => x.SetRejected(request.Id), Times.Once);
        }


        private Ride CreateRide()
        {
            return new Ride
            {
                Id = Guid.NewGuid(),
                PassengerId = Guid.NewGuid(),
                PickupLatitude = 10,
                PickupLongitude = 20,
                PickupLocation = "Point A",
                DropLocation = "Point B",
                EstimatedFare = 200,
                EstimatedDistanceKm = 5,
                EstimatedDurationMinutes = 10,
                VehicleTypeId = Guid.NewGuid(),
                Passenger = new User
                {
                    Id = Guid.NewGuid(),
                    FullName = "Passenger"
                }
            };
        }

        private Driver CreateDriver(Guid vehicleTypeId)
        {
            return new Driver
            {
                Id = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                IsOnline = true,
                IsAvailable = true,
                IsApproved = true,
                CurrentLatitude = 10,
                CurrentLongitude = 20,
                DriverVehicle = new DriverVehicle
                {
                    VehicleTypeId = vehicleTypeId
                }
            };
        }

        private void SetupRideAndDriver(Ride ride, Driver driver)
        {
            _unitOfWorkMock.Setup(x => x.Rides.Query())
                .Returns(new List<Ride> { ride }.AsQueryable().BuildMock());

            _unitOfWorkMock.Setup(x => x.Drivers.Query())
                .Returns(new List<Driver> { driver }.AsQueryable().BuildMock());
        }
    }
}
