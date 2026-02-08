using AssetManagement.Data.Context;
using AssetManagement.Models.Entities;
using AssetManagement.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            if (!await _context.Users.AnyAsync(u => u.Role == UserRole.Admin))
            {
                _context.Users.Add(new User
                {
                    FullName = "System Admin",
                    Email = "admin@company.com",
                    Password = "Admin@123", 
                    Role = UserRole.Admin
                });

                await _context.SaveChangesAsync();
            }
        }
    }
}

