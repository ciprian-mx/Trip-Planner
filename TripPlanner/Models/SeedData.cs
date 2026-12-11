using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Data;

namespace TripPlanner.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new ApplicationDbContext(
            serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
        {
            if (context.Roles.Any())
            {
                return;
            }

            context.Roles.AddRange(
                new IdentityRole { Id = "b4073c3f-5978-4fa6-8147-743e284e0bef", Name = "Admin", NormalizedName = "Admin".ToUpper() },
                new IdentityRole { Id = "713994e6-d395-4f38-ba6b-b030e12ed581", Name = "Member", NormalizedName = "Member".ToUpper() }
            );

            var hasher = new PasswordHasher<ApplicationUser>();

            context.Users.AddRange(
                new ApplicationUser
                {
                    Id = "189c67d8-1660-4fc7-a13b-b2caba76c7ee",
                    UserName = "admin@test.com",
                    EmailConfirmed = true,
                    NormalizedEmail = "ADMIN@TEST.COM",
                    Email = "admin@test.com",
                    NormalizedUserName = "ADMIN@TEST.COM",
                    SecurityStamp = Guid.NewGuid().ToString(),
                    PasswordHash = hasher.HashPassword(null!, "Admin1!")
                },
                new ApplicationUser
                {
                    Id = "19710888-9108-4a1f-ad8f-2193745d7322",
                    UserName = "member@test.com",
                    EmailConfirmed = true,
                    NormalizedEmail = "MEMBER@TEST.COM",
                    Email = "member@test.com",
                    NormalizedUserName = "MEMBER@TEST.COM",
                    SecurityStamp = Guid.NewGuid().ToString(),
                    PasswordHash = hasher.HashPassword(null!, "Member1!")
                }
            );

            context.UserRoles.AddRange(
                new IdentityUserRole<string> { RoleId = "b4073c3f-5978-4fa6-8147-743e284e0bef", UserId = "189c67d8-1660-4fc7-a13b-b2caba76c7ee" },
                new IdentityUserRole<string> { RoleId = "713994e6-d395-4f38-ba6b-b030e12ed581", UserId = "19710888-9108-4a1f-ad8f-2193745d7322" }
            );

            context.SaveChanges();
        }
    }
}