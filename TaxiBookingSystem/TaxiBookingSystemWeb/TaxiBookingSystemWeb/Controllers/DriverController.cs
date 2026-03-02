using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TaxiBookingSystemWeb.Models.ViewModels.Driver;
using TaxiBookingSystemWeb.Models.ViewModels.Ride;
using TaxiBookingSystemWeb.Services.Interfaces;

namespace TaxiBookingSystemWeb.Controllers
{
    public class DriverController : Controller
    {
        private readonly IDriverService _driverService;
        private readonly IPassengerService _passengerService;

        public DriverController(IDriverService driverService, IPassengerService passengerService)
        {
            _driverService = driverService;
            _passengerService = passengerService;
        }

        private string GetToken()
        {
            var token = HttpContext.Session.GetString("Token");

            if (string.IsNullOrEmpty(token))
                throw new Exception("User not authenticated.");

            return token;
        }

        [HttpGet]
        public IActionResult SelectRole()
        {
            return View(new RoleSelectionViewModel());
        }

        [HttpPost]
        public IActionResult SelectRole(RoleSelectionViewModel model)
        {
            HttpContext.Session.SetString("SelectedRole", model.SelectedRole);

            if (model.SelectedRole == "Passenger")
                return RedirectToAction("SwitchToPassenger");

            return RedirectToAction("Dashboard");
        }

        public async Task<IActionResult> Dashboard()
        {
            var profile = await _driverService.GetProfileAsync(GetToken());

            if (profile == null)
                return RedirectToAction("Apply");

            if (!profile.IsApproved)
                return RedirectToAction("PendingApproval");

            if (profile.CurrentRideId != null)
                return RedirectToAction("ActiveRide", new { rideId = profile.CurrentRideId });

            return View(profile);   
        }

        [HttpGet]
        public async Task<IActionResult> Apply()
        {
            var vehicleTypes = await _driverService.GetVehicleTypesAsync(GetToken());

            var model = new RegisterVehicleViewModel
            {
                VehicleTypes = vehicleTypes.Select(v => new SelectListItem
                {
                    Value = v.Id.ToString(),
                    Text = v.Name
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Apply(RegisterVehicleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var vehicleTypes = await _driverService.GetVehicleTypesAsync(GetToken());

                model.VehicleTypes = vehicleTypes.Select(v => new SelectListItem
                {
                    Value = v.Id.ToString(),
                    Text = v.Name
                }).ToList();

                return View(model);
            }

            await _driverService.RegisterVehicleAsync(GetToken(), model);

            return RedirectToAction("Dashboard");
        }

        [HttpGet]
        public IActionResult RegisterVehicle()
        {
            return View(new RegisterVehicleViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> RegisterVehicle(RegisterVehicleViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _driverService.RegisterVehicleAsync(GetToken(), model);

            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public async Task<IActionResult> GoOnline([FromBody] UpdateLocationViewModel model)
        {
            await _driverService.GoOnlineAsync(GetToken(), model);
            return Ok();
        }

        public async Task<IActionResult> GoOffline()
        {
            await _driverService.GoOfflineAsync(GetToken());
            return RedirectToAction("Dashboard");
        }

        public async Task<IActionResult> UpdateLocation()
        {
            return View(new UpdateLocationViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> UpdateLocation(UpdateLocationViewModel model)
        {
            await _driverService.UpdateLocationAsync(GetToken(), model);
            return RedirectToAction("Dashboard");
        }

        public async Task<IActionResult> RideHistory()
        {
            var rides = await _driverService.GetDriverRidesAsync(GetToken());
            return View(rides);
        }

        [HttpPost]
        public async Task<IActionResult> AcceptRide(Guid rideRequestId)
        {
            await _driverService.AcceptRideAsync(GetToken(), rideRequestId);
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> RejectRide(Guid rideRequestId)
        {
            await _driverService.RejectRideAsync(GetToken(), rideRequestId);
            return Ok();
        }
        public async Task<IActionResult> ActiveRide(Guid rideId)
        {
            var ride = await _driverService.GetRideDetailsAsync(GetToken(), rideId);

            if (ride == null)
                return NotFound();

            var model = new ActiveRideViewModel
            {
                RideId = ride.RideId,
                PickupLocation = ride.PickupLocation,
                DropLocation = ride.DropLocation,
                PassengerName = ride.PassengerName,
                Fare = ride.EstimatedFare,
                Status = ride.Status,
                IsPaid = ride.IsPaid
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> StartRide(ActiveRideViewModel model)
        {
            await _driverService.StartRideAsync(
                GetToken(),
                model.RideId,
                model.EnteredPin
            );

            return RedirectToAction("ActiveRide", new { rideId = model.RideId });
        }

        [HttpPost]
        public async Task<IActionResult> CompleteRide(Guid rideId)
        {
            await _driverService.CompleteRideAsync(GetToken(), rideId);
            return RedirectToAction("ActiveRide", new { rideId });
        }

        [HttpPost]
        public async Task<IActionResult> CancelRide(CancelRideViewModel model)
        {
            await _driverService.CancelRideAsync(GetToken(), model);
            return RedirectToAction("Dashboard");
        }

        public async Task<IActionResult> SwitchToPassenger()
        {
            await _driverService.GoOfflineAsync(GetToken());

            HttpContext.Session.SetString("SelectedRole", "Passenger");

            return RedirectToAction("BookRide", "Passenger");
        }

        public async Task<IActionResult> SwitchToDriver()
        {
            var activeRide = await _passengerService.GetActiveRideAsync(GetToken());

            if (activeRide != null)
            {
                TempData["Error"] = "You cannot switch roles while having an active ride.";
                return RedirectToAction("RideDetails", "Passenger", new { rideId = activeRide.RideId });
            }

            HttpContext.Session.SetString("SelectedRole", "Driver");

            return RedirectToAction("Dashboard");
        }
    }
}