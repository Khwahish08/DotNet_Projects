using ECommerceCompanyDataAccessLayer.Models;

namespace ECommerceCompanyDataAccessLayer.Services
{
    public interface ICustomerService
    {
        List<Customer> GetAllCustomers();
        Customer GetCustomerById(int id);
    }

}
