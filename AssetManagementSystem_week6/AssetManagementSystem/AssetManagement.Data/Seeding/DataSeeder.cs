using AssetManagement.Data.Context;
using AssetManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace AssetManagement.Data.Seeding
{
    public class DataSeeder
    {
        private readonly AppDbContext _context;

        public DataSeeder(AppDbContext context)
        {
            _context = context;
        }

        public async Task SeedAdminAsync()
        {
            var adminRole = await _context.UserRoles
                .FirstOrDefaultAsync(r => r.RoleName == "Admin");

            if (adminRole == null)
                return; 

            var adminExists = await _context.Users
                .AnyAsync(u => u.UserRoleId == adminRole.UserRoleId);

            if (!adminExists)
            {
                var adminUser = new User
                {
                    FullName = "System Admin",
                    Email = "admin@company.com",
                    Password = HashPassword("Admin@123"),
                    UserRoleId = adminRole.UserRoleId
                };

                await _context.Users.AddAsync(adminUser);
                await _context.SaveChangesAsync();
            }
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}

