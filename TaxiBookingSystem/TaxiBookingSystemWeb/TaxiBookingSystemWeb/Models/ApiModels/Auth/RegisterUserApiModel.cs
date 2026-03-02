namespace TaxiBookingSystemWeb.Models.ApiModels.Auth
{
    public class RegisterUserApiModel
    {
            public string FullName { get; set; }
            public string Email { get; set; }
            public string PhoneNumber { get; set; }
            public string Password { get; set; }
            public string Role { get; set; }
    }
}
