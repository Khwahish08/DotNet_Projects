//using Microsoft.AspNetCore.Mvc;
//using TaxiBookingSystemWeb.Models.ViewModels.Rating;
//using TaxiBookingSystemWeb.Models.ViewModels.Ride;
//using TaxiBookingSystemWeb.Services.Interfaces;

//namespace TaxiBookingSystemWeb.Controllers
//{
//    public class PassengerController : Controller
//    {
//        private readonly IPassengerService _service;

//        public PassengerController(IPassengerService service)
//        {
//            _service = service;
//        }

//        private string GetToken()
//        {
//            var token = HttpContext.Session.GetString("Token");

//            if (string.IsNullOrEmpty(token))
//                throw new Exception("User not authenticated.");

//            return token;
//        }

//        [HttpGet]
//        public async Task<IActionResult> Dashboard()
//        {
//            var activeRide = await _service.GetActiveRideAsync(GetToken());

//            if (activeRide != null)
//                return View(activeRide);

//            return View(null);
//        }

//        [HttpGet]
//        public async Task<IActionResult> BookRide()
//        {
//            var activeRide = await _service.GetActiveRideAsync(GetToken());

//            if (activeRide != null)
//                return RedirectToAction("RideDetails", new { rideId = activeRide.RideId });

//            return View(new BookRideViewModel());
//        }

//        //[HttpPost]
//        //public async Task<IActionResult> Estimate(BookRideViewModel model)
//        //{
//        //    try
//        //    {
//        //        model.Estimates = await _service.EstimateFareAsync(GetToken(), model);

//        //        return View(model);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        ModelState.AddModelError("", ex.Message);
//        //        return View("BookRide", model);
//        //    }
//        //}

//        [HttpPost]
//        public async Task<IActionResult> Estimate([FromBody] BookRideViewModel model)
//        {
//            try
//            {
//                var estimates = await _service.EstimateFareAsync(GetToken(), model);

//                return Json(estimates);
//            }
//            catch (Exception ex)
//            {
//                return BadRequest(ex.Message);
//            }
//        }

//        //[HttpPost]
//        //public async Task<IActionResult> ConfirmRide(BookRideViewModel model, Guid vehicleTypeId)
//        //{
//        //    try
//        //    {
//        //        var rideId = await _service.CreateRideAsync(GetToken(), model, vehicleTypeId);

//        //        return RedirectToAction("Searching",
//        //            new { rideId });
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        ModelState.AddModelError("", ex.Message);
//        //        return View("BookRide", model);
//        //    }
//        //}

//        [HttpPost]
//        public async Task<IActionResult> ConfirmRide(Guid vehicleTypeId)
//        {
//            try
//            {
//                var model = new BookRideViewModel(); 
//                var rideId = await _service.CreateRideAsync(GetToken(), model, vehicleTypeId);

//                return Json(new { rideId });
//            }
//            catch (Exception ex)
//            {
//                return BadRequest(ex.Message);
//            }
//        }

//        public IActionResult Searching(Guid rideId)
//        {
//            ViewBag.RideId = rideId;
//            return View();
//        }

//        [HttpGet]
//        public async Task<IActionResult> GetRideStatus(Guid rideId)
//        {
//            var ride = await _service.GetRideDetailsViewModelAsync(GetToken(), rideId);
//            return Json(new { status = ride.Status });
//        }

//        public async Task<IActionResult> RideDetails(Guid rideId)
//        {
//            var viewModel = await _service
//                .GetRideDetailsViewModelAsync(GetToken(), rideId);

//            if (viewModel == null)
//                return NotFound();

//            return View(viewModel);
//        }

//        [HttpPost]
//        public async Task<IActionResult> MarkPaid(Guid rideId)
//        {
//            await _service.MarkRidePaidAsync(GetToken(), rideId);
//            return RedirectToAction("RateDriver", new { rideId });
//        }

//        [HttpGet]
//        public IActionResult RateDriver(Guid rideId)
//        {
//            return View(new CreateRatingViewModel { RideId = rideId });
//        }

//        //[HttpPost]
//        //public async Task<IActionResult> Cancel(CancelRideViewModel model)
//        //{
//        //    try
//        //    {
//        //        await _service.CancelRideAsync(
//        //            GetToken(),
//        //            model);

//        //        return RedirectToAction("RideHistory");
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        TempData["Error"] = ex.Message;
//        //        return RedirectToAction("RideDetails",
//        //            new { rideId = model.RideId });
//        //    }
//        //}

//        public async Task<IActionResult> RideHistory()
//        {
//            var rides = await _service.GetPassengerRidesAsync(GetToken());

//            return View(rides);
//        }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using TaxiBookingSystemWeb.Models.ViewModels.Ride;
using TaxiBookingSystemWeb.Services.Interfaces;

namespace TaxiBookingSystemWeb.Controllers
{
    public class PassengerController : Controller
    {
        private readonly IPassengerService _service;

        public PassengerController(IPassengerService service)
        {
            _service = service;
        }

        private string GetToken()
        {
            var token = HttpContext.Session.GetString("Token");

            if (string.IsNullOrEmpty(token))
                throw new Exception("User not authenticated.");

            return token;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var activeRide = await _service.GetActiveRideAsync(GetToken());
            return View(activeRide); 
        }

        [HttpPost]
        public async Task<IActionResult> Estimate([FromBody] BookRideViewModel model)
        {
            try
            {
                var estimates = await _service.EstimateFareAsync(GetToken(), model);
                return Ok(estimates);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmRide([FromBody] ConfirmRideRequest request)
        {
            try
            {
                var rideId = await _service.CreateRideAsync(
                    GetToken(),
                    request.BookRide,
                    request.VehicleTypeId);

                return Ok(new { rideId });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetRideStatus(Guid rideId)
        {
            var ride = await _service
                .GetRideDetailsViewModelAsync(GetToken(), rideId);

            return Ok(new
            {
                status = ride.Status,
                driverName = ride.DriverName,
                driverPhone = ride.DriverPhone,
                vehicleModel = ride.VehicleModel,
                vehicleNumber = ride.VehicleNumber,
                color = ride.VehicleColor,
                pin = ride.Pin,
            });
        }

        [HttpPost]
        public async Task<IActionResult> Cancel([FromBody] CancelRideViewModel model)
        {
            try
            {
                await _service.CancelRideAsync(GetToken(), model);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> MarkPaid([FromBody] MarkPaidRequest request)
        {
            if (request == null)
                return BadRequest("Request is null");

            if (request.RideId == Guid.Empty)
                return BadRequest("RideId is empty");

            await _service.MarkRidePaidAsync(GetToken(), request.RideId);

            return Ok();
        }

        public async Task<IActionResult> RideHistory()
        {
            var rides = await _service.GetPassengerRidesAsync(GetToken());
            return View(rides);
        }
    }

    public class ConfirmRideRequest
    {
        public BookRideViewModel BookRide { get; set; } = new();
        public Guid VehicleTypeId { get; set; }
    }

    public class MarkPaidRequest
    {
        public Guid RideId { get; set; }
    }
}
