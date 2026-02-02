using ECommerceCompanyDataAccessLayer.Data;
using ECommerceCompanyDataAccessLayer.Models;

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
    }
}
