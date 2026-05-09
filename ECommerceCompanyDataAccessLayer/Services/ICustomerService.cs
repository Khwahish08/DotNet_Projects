using ECommerceCompanyDataAccessLayer.Models;
using ECommerceCompanyDataAccessLayer.ViewModels;

namespace ECommerceCompanyDataAccessLayer.Services
{
    public interface ICustomerService
    {
        List<Customer> GetAllCustomers();
        Customer GetCustomerById(int id);
        public List<CustomerLocationViewModel> GetCustomersByLocation();
    }

}
