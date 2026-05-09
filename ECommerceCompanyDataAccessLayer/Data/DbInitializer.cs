using ECommerceCompanyDataAccessLayer.Data;
using ECommerceCompanyDataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceCompanyDataAccessLayer.Data
{
    public static class DbInitializer
    {
        public static void SeedAdmin(AppDbContext context)
        {
            context.Database.EnsureCreated();

            if (!context.Users.Any(user => user.Userid == "admin"))
            {
                context.Users.Add(new User
                {
                    Userid = "admin",
                    Password = "admin123",  
                    Role = "Admin"
                });
                context.SaveChanges();
            }
        }
    }
}
