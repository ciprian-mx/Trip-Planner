using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Data;
using ActivityEntity = TripPlanner.Models.Activity;

namespace TripPlanner.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new ApplicationDbContext(
            serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

        context.Database.Migrate();

        bool hasUsersOrTrips = context.Users.Any() || context.Trips.Any();
        if (hasUsersOrTrips)
        {
            return;
        }

        const string adminRoleId = "b4073c3f-5978-4fa6-8147-743e284e0bef";
        const string memberRoleId = "713994e6-d395-4f38-ba6b-b030e12ed581";

        if (!context.Roles.Any())
        {
            context.Roles.AddRange(
                new IdentityRole { Id = adminRoleId, Name = "Admin", NormalizedName = "ADMIN" },
                new IdentityRole { Id = memberRoleId, Name = "Member", NormalizedName = "MEMBER" }
            );
        }

        const string adminId = "189c67d8-1660-4fc7-a13b-b2caba76c7ee";
        const string member1Id = "19710888-9108-4a1f-ad8f-2193745d7322";
        const string member2Id = "2a821999-0219-4b2e-be9a-c304856e8433";

        var hasher = new PasswordHasher<ApplicationUser>();

        var adminUser = new ApplicationUser
        {
            Id = adminId,
            UserName = "admin@test.com",
            NormalizedUserName = "ADMIN@TEST.COM",
            Email = "admin@test.com",
            NormalizedEmail = "ADMIN@TEST.COM",
            EmailConfirmed = true,
            SecurityStamp = Guid.NewGuid().ToString(),
            PasswordHash = hasher.HashPassword(null!, "Admin1!")
        };

        var member1User = new ApplicationUser
        {
            Id = member1Id,
            UserName = "member1@test.com",
            NormalizedUserName = "MEMBER1@TEST.COM",
            Email = "member1@test.com",
            NormalizedEmail = "MEMBER1@TEST.COM",
            EmailConfirmed = true,
            SecurityStamp = Guid.NewGuid().ToString(),
            PasswordHash = hasher.HashPassword(null!, "Member1!")
        };

        var member2User = new ApplicationUser
        {
            Id = member2Id,
            UserName = "member2@test.com",
            NormalizedUserName = "MEMBER2@TEST.COM",
            Email = "member2@test.com",
            NormalizedEmail = "MEMBER2@TEST.COM",
            EmailConfirmed = true,
            SecurityStamp = Guid.NewGuid().ToString(),
            PasswordHash = hasher.HashPassword(null!, "Member1!")
        };

        context.Users.AddRange(adminUser, member1User, member2User);

        context.UserRoles.AddRange(
            new IdentityUserRole<string> { RoleId = adminRoleId, UserId = adminId },
            new IdentityUserRole<string> { RoleId = memberRoleId, UserId = member1Id },
            new IdentityUserRole<string> { RoleId = memberRoleId, UserId = member2Id }
        );

        var romaTrip = new Trip
        {
            Title = "City break la Roma",
            Description = "Plimbări prin centrul istoric, Colosseum, Vatican și trattorii locale.",
            StartDate = new DateTime(2026, 5, 10, 9, 0, 0),
            EndDate = new DateTime(2026, 5, 14, 18, 0, 0)
        };

        var bucegiTrip = new Trip
        {
            Title = "Excursie în Bucegi",
            Description = "Traseu montan de weekend cu plecare din Bușteni și cazare la cabană.",
            StartDate = new DateTime(2026, 6, 19, 8, 0, 0),
            EndDate = new DateTime(2026, 6, 21, 19, 0, 0)
        };

        var varaTrip = new Trip
        {
            Title = "Tabără de vară",
            Description = "Câteva zile de relaxare, plajă, caiac și ieșiri de seară.",
            StartDate = new DateTime(2026, 7, 12, 10, 0, 0),
            EndDate = new DateTime(2026, 7, 18, 17, 0, 0)
        };

        context.Trips.AddRange(romaTrip, bucegiTrip, varaTrip);
        context.SaveChanges();

        var activities = new List<ActivityEntity>
        {
            new ActivityEntity
            {
                TripId = romaTrip.Id,
                Title = "Rezervare bilete Colosseum și Forum",
                Description = "Luăm biletele din timp pentru intrarea de dimineață.",
                Status = ActivityStatus.Completed,
                StartDate = new DateTime(2026, 5, 11, 9, 30, 0),
                EndDate = new DateTime(2026, 5, 11, 12, 30, 0),
                AssignedUserId = member1Id,
                UpdatedAt = DateTime.Now
            },
            new ActivityEntity
            {
                TripId = romaTrip.Id,
                Title = "Cină în Trastevere",
                Description = "Rezervare la o trattorie cu paste artizanale.",
                Status = ActivityStatus.InProgress,
                StartDate = new DateTime(2026, 5, 11, 19, 30, 0),
                EndDate = new DateTime(2026, 5, 11, 22, 0, 0),
                AssignedUserId = member2Id,
                UpdatedAt = DateTime.Now
            },
            new ActivityEntity
            {
                TripId = bucegiTrip.Id,
                Title = "Urcare spre Crucea Caraiman",
                Description = "Verificăm prognoza meteo și echipamentul de munte.",
                Status = ActivityStatus.ToDo,
                StartDate = new DateTime(2026, 6, 20, 8, 30, 0),
                EndDate = new DateTime(2026, 6, 20, 15, 0, 0),
                AssignedUserId = member1Id,
                UpdatedAt = DateTime.Now
            },
            new ActivityEntity
            {
                TripId = bucegiTrip.Id,
                Title = "Confirmare locuri la cabană",
                Description = "Stabilim avansul și orele de sosire pentru grup.",
                Status = ActivityStatus.Completed,
                StartDate = new DateTime(2026, 6, 19, 14, 0, 0),
                EndDate = new DateTime(2026, 6, 19, 16, 0, 0),
                AssignedUserId = adminId,
                UpdatedAt = DateTime.Now
            },
            new ActivityEntity
            {
                TripId = varaTrip.Id,
                Title = "Tură cu caiacul la răsărit",
                Description = "Închiriere echipament și instructaj scurt pe apă.",
                Status = ActivityStatus.ToDo,
                StartDate = new DateTime(2026, 7, 14, 6, 30, 0),
                EndDate = new DateTime(2026, 7, 14, 9, 30, 0),
                AssignedUserId = member2Id,
                UpdatedAt = DateTime.Now
            },
            new ActivityEntity
            {
                TripId = varaTrip.Id,
                Title = "Listă cumpărături și jocuri de tabără",
                Description = "Pregătim proviziile și jocurile de grup.",
                Status = ActivityStatus.InProgress,
                StartDate = new DateTime(2026, 7, 12, 16, 0, 0),
                EndDate = new DateTime(2026, 7, 12, 18, 0, 0),
                AssignedUserId = member1Id,
                UpdatedAt = DateTime.Now
            }
        };

        context.Activities.AddRange(activities);
        context.SaveChanges();
    }
}
