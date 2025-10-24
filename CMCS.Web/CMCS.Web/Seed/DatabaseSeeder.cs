using CMCS.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace CMCS.Web.Data.Seed
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            if (!context.Users.Any())
            {
                context.Users.AddRange(
                    new User { Username = "lecturer1", Email = "lecturer1@example.com", PasswordHash = "test", Role = Role.Lecturer },
                    new User { Username = "coordinator1", Email = "coordinator1@example.com", PasswordHash = "test", Role = Role.Coordinator },
                    new User { Username = "manager1", Email = "manager1@example.com", PasswordHash = "test", Role = Role.Manager }
                );

                await context.SaveChangesAsync();
            }
        }
    }
}