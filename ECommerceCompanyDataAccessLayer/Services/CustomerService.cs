using ECommerceCompanyDataAccessLayer.Data;
using ECommerceCompanyDataAccessLayer.Models;
using ECommerceCompanyDataAccessLayer.ViewModels;

namespace ECommerceCompanyDataAccessLayer.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly AppDbContext _context;

        public CustomerService(AppDbContext context)
        {
            _context = context;
        }

        public List<Customer> GetAllCustomers()
        {
            return _context.Customers
                .OrderBy(customer => customer.Name)
                .ToList();
        }

        public Customer GetCustomerById(int id)
        {
            return _context.Customers
                .FirstOrDefault(customer => customer.CustomerId == id);
        }

        public List<CustomerLocationViewModel> GetCustomersByLocation()
        {
            return _context.Customers
                .GroupBy(c => c.City)
                .Select(g => new CustomerLocationViewModel
                {
                    City = g.Key,
                    CustomerCount = g.Count()
                })
                .OrderByDescending(x => x.CustomerCount)
                .ToList();
        }
    }
}
