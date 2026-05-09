using ECommerceCompanyDataAccessLayer.Models;

namespace ECommerceCompanyDataAccessLayer.Services
{
    public interface IAccountService
    {
        User? Login(string username, string password);
        bool Signup(string name, string city, string username, string password);

        Customer? GetCustomerProfile(string username);
        bool UpdateCustomerProfile(string username, string name, string city);
    }

}
