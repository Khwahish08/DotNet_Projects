namespace TaxiBookingSystemWeb.Models.ApiModels.Auth
{
    public class LoginResponseModel
    {
        public string Token { get; set; } = default!;
        public string Role { get; set; } = default!;
        public Guid UserId { get; set; } = default;
    }
}
