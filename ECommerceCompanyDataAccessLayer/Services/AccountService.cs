using ECommerceCompanyDataAccessLayer.Data;
using ECommerceCompanyDataAccessLayer.Models;

namespace ECommerceCompanyDataAccessLayer.Services
{
    public class AccountService : IAccountService
    {
        private readonly AppDbContext _context;

        public AccountService(AppDbContext context)
        {
            _context = context;
        }

        private static readonly List<User> _adminUsers = new()
        {
            new User
            {
                Userid = "admin",
                Password = "admin123",
                Role = "Admin"
            }
        };

        public User? Login(string username, string password)
        {
            return _context.Users
                .FirstOrDefault(user => user.Userid == username && user.Password == password);
        }

        public bool Signup(string name, string city, string username, string password)
        {
            if (_context.Users.Any(user => user.Userid == username))
                return false;

            var customer = new Customer
            {
                Name = name,
                City = city,
                Userid = username
            };

            _context.Customers.Add(customer);
            _context.SaveChanges();

            var user = new User
            {
                Userid = username,
                Password = password,
                Role = "Customer"
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return true;
        }

        public Customer? GetCustomerProfile(string username)
        {
            return _context.Customers
                .FirstOrDefault(customer => customer.Userid == username);
        }

        public bool UpdateCustomerProfile(string username, string name, string city)
        {
            var customer = _context.Customers
                .FirstOrDefault(customer => customer.Userid == username);

            if (customer == null)
                return false;

            customer.Name = name;
            customer.City = city;

            _context.SaveChanges();
            return true;
        }
    }
}
