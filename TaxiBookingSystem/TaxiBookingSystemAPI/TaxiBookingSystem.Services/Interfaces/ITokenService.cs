namespace TaxiBookingSystem.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
