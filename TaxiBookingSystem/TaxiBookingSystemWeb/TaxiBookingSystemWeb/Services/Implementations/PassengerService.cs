using System.Net.Http.Headers;
using TaxiBookingSystemWeb.Models.ApiModels.Ride;
using TaxiBookingSystemWeb.Models.ViewModels.Ride;
using TaxiBookingSystemWeb.Services.Interfaces;

namespace TaxiBookingSystemWeb.Services.Implementations
{
    public class PassengerService : IPassengerService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private readonly IGeocodingService _geocodingService;

        public PassengerService(HttpClient httpClient, IConfiguration config, IGeocodingService geocodingService)
        {
            _httpClient = httpClient;
            _baseUrl = config["ApiSettings:BaseUrl"]!;
            _geocodingService = geocodingService;
        }

        private void SetToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        private async Task EnsureSuccessAsync(HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }
        }

        public async Task<List<EstimateFareResponseApiModel>> EstimateFareAsync(string token, BookRideViewModel model)
        {
            SetToken(token);

            var (pickupLatitude, pickupLongitude) =
                await _geocodingService.GetCoordinatesAsync(model.PickupLocation);

            var (dropLatitude, dropLongitude) =
                await _geocodingService.GetCoordinatesAsync(model.DropLocation);

            model.PickupLatitude = pickupLatitude;
            model.PickupLongitude = pickupLongitude;
            model.DropLatitude = dropLatitude;
            model.DropLongitude = dropLongitude;

            var estimateRequest = new EstimateFareApiModel
            {
                PickupLatitude = pickupLatitude,
                PickupLongitude = pickupLongitude,
                DropLatitude = dropLatitude,
                DropLongitude = dropLongitude
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"{_baseUrl}/ride/estimate",
                estimateRequest);

            await EnsureSuccessAsync(response);

            return await response.Content
                   .ReadFromJsonAsync<List<EstimateFareResponseApiModel>>()
                   ?? new List<EstimateFareResponseApiModel>();
        }

        //public async Task<Guid> CreateRideAsync(string token, BookRideViewModel model, Guid vehicleTypeId)
        //{
        //    SetToken(token);

        //    var request = new CreateRideApiModel
        //    {
        //        PickupLocation = model.PickupLocation,
        //        DropLocation =  model.DropLocation,
        //        PickupLatitude = model.PickupLatitude,
        //        PickupLongitude = model.PickupLongitude,
        //        DropLatitude = model.DropLatitude,
        //        DropLongitude = model.DropLongitude,
        //        VehicleTypeId = vehicleTypeId
        //    };

        //    var response = await _httpClient.PostAsJsonAsync(
        //        $"{_baseUrl}/ride",
        //        request);

        //    await EnsureSuccessAsync(response);

        //    var result = await response.Content
        //        .ReadFromJsonAsync<RideResponseApiModel>();

        //    return result!.RideId;
        //}

        public async Task<Guid> CreateRideAsync(string token, BookRideViewModel model, Guid vehicleTypeId)
        {
            SetToken(token);

            var (pickupLat, pickupLng) =
                await _geocodingService.GetCoordinatesAsync(model.PickupLocation);

            var (dropLat, dropLng) =
                await _geocodingService.GetCoordinatesAsync(model.DropLocation);

            var request = new CreateRideApiModel
            {
                PickupLocation = model.PickupLocation,
                DropLocation = model.DropLocation,
                PickupLatitude = pickupLat,
                PickupLongitude = pickupLng,
                DropLatitude = dropLat,
                DropLongitude = dropLng,
                VehicleTypeId = vehicleTypeId
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"{_baseUrl}/ride",
                request);

            await EnsureSuccessAsync(response);

            var result = await response.Content
                .ReadFromJsonAsync<RideResponseApiModel>();

            return result!.RideId;
        }

        public async Task<RideDetailsApiModel?> GetRideDetailsAsync(string token, Guid rideId)
        {
            SetToken(token);

            var response = await _httpClient.GetAsync(
                $"{_baseUrl}/ride/{rideId}");

            await EnsureSuccessAsync(response);

            return await response.Content
                .ReadFromJsonAsync<RideDetailsApiModel>();
        }

        public async Task<RideDetailsApiModel?> GetActiveRideAsync(string token)
        {
            SetToken(token);

            var response = await _httpClient.GetAsync(
                $"{_baseUrl}/ride/active-passenger");

            if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
                return null;

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content
                .ReadFromJsonAsync<RideDetailsApiModel>();
        }

        public async Task<RideDetailsViewModel?> GetRideDetailsViewModelAsync(string token, Guid rideId)
        {
            SetToken(token);

            var ride = await GetRideDetailsAsync(token, rideId);

            if (ride == null)
                return null;

            var reasons = await GetCancellationReasonsAsync(token);

            return new RideDetailsViewModel
            {
                RideId = ride.RideId,
                Status = ride.Status,

                DriverName = ride.DriverName,
                DriverPhone = ride.DriverPhone,
                VehicleColor = ride.VehicleColor,
                VehicleModel = ride.VehicleModel,
                VehicleNumber = ride.VehicleNumber,
                EstimatedFare = ride.EstimatedFare,
                Pin = ride.Pin,

                CancellationReasons = reasons
            };
        }

        public async Task CancelRideAsync(string token, CancelRideViewModel model)
        {
            SetToken(token);

            var request = new CancelRideApiModel
            {
                RideId = model.RideId,
                CancellationReasonId = model.CancellationReasonId
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"{_baseUrl}/ride/cancel",
                request);

            await EnsureSuccessAsync(response);
        }

        public async Task MarkRidePaidAsync(string token, Guid rideId)
        {
            SetToken(token);

            var response = await _httpClient.PostAsync(
                $"{_baseUrl}/ride/{rideId}/pay", null);

            await EnsureSuccessAsync(response);
        }

        public async Task<List<RideDetailsApiModel>> GetPassengerRidesAsync(string token)
        {
            SetToken(token);

            var response = await _httpClient.GetAsync(
                $"{_baseUrl}/ride/passenger-rides");

            await EnsureSuccessAsync(response);

            return await response.Content
                   .ReadFromJsonAsync<List<RideDetailsApiModel>>()
                   ?? new List<RideDetailsApiModel>();
        }

        public async Task<List<CancellationReasonApiModel>> GetCancellationReasonsAsync(string token)
        {
            SetToken(token);

            var response = await _httpClient.GetAsync(
                $"{_baseUrl}/ride/cancellation-reasons");

            await EnsureSuccessAsync(response);

            return await response.Content
                .ReadFromJsonAsync<List<CancellationReasonApiModel>>()
                ?? new List<CancellationReasonApiModel>();
        }
    }
}