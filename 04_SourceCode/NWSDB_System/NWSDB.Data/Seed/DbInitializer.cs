using Microsoft.EntityFrameworkCore;
using NWSDB.Data.Context;
using NWSDB.Models.Entities;

namespace NWSDB.Data.Seed
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(NwsdbDbContext context)
        {
            // Make sure database exists and migrations are applied
            await context.Database.MigrateAsync();

            // Check whether admin user already exists
            var adminExists = await context.Users
                .AnyAsync(u => u.Username == "admin");

            if (!adminExists)
            {
                var adminUser = new User
                {
                    Username = "admin",

                    PasswordHash =
                        BCrypt.Net.BCrypt.HashPassword("Admin123!"),

                    RoleId = 1
                };

                context.Users.Add(adminUser);

                await context.SaveChangesAsync();
            }
        }
    }
}