using BookHotelApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BookHotelApi.Data
{
    public static class DataSeeder
    {
        public static void SeedAll(BookHotelApiContext context)
        {
            context.Database.Migrate();

            SeedRoles(context);
            SeedAdminUser(context);
            SeedRooms(context);
            SeedExtras(context);
        }

        private static void SeedRoles(BookHotelApiContext context)
        {
            if (context.Roles.Any()) return;

            context.Roles.AddRange(new[]
            {
                new Role { RoleName = "Utilisateur" },
                new Role { RoleName = "Responsable" },
                new Role { RoleName = "Administrateur" }
            });

            context.SaveChanges();
        }

        private static void SeedAdminUser(BookHotelApiContext context)
        {
            var admin_lastname = Environment.GetEnvironmentVariable("DEFAULT_USER_LASTNAME");
            var admin_firstname = Environment.GetEnvironmentVariable("DEFAULT_USER_FIRSTNAME");
            var admin_email = Environment.GetEnvironmentVariable("DEFAULT_USER_EMAIL");
            var admin_password = Environment.GetEnvironmentVariable("DEFAULT_USER_PASSWORD");

            if (context.Users.Any(u => u.UserEmail == admin_email))
                return;

            if (string.IsNullOrWhiteSpace(admin_email) ||
                string.IsNullOrWhiteSpace(admin_password) ||
                string.IsNullOrWhiteSpace(admin_lastname) ||
                string.IsNullOrWhiteSpace(admin_firstname))
                return;

            var adminRole = context.Roles.First(r => r.RoleName == "Administrateur");

            context.Users.Add(new User
            {
                UserLastname = admin_lastname!,
                UserFirstname = admin_firstname!,
                UserEmail = admin_email!,
                UserPassword = BCrypt.Net.BCrypt.HashPassword(admin_password),
                UserRoleId = adminRole.RoleId
            });

            context.SaveChanges();
        }

        private static void SeedRooms(BookHotelApiContext context)
        {
            if (context.Rooms.Any()) return;

            context.Rooms.AddRange(new[]
            {
                new Room {
                    RoomName = "Chambre 1",
                    RoomDescription = "Description 1",
                    RoomPrice = 100,
                    RoomCapacity = 2,
                    RoomStar = 2,
                    RoomIsOpen = true
                },
                new Room {
                    RoomName = "Chambre 2",
                    RoomDescription = "Description 2",
                    RoomPrice = 900,
                    RoomCapacity = 3,
                    RoomStar = 4,
                    RoomIsOpen = true
                },
                new Room {
                    RoomName = "Chambre 3",
                    RoomDescription = "Description 3",
                    RoomPrice = 1000,
                    RoomCapacity = 5,
                    RoomStar = 5,
                    RoomIsOpen = false
                }
            });

            context.SaveChanges();
        }

        private static void SeedExtras(BookHotelApiContext context)
        {
            if (context.Extras.Any()) return;

            context.Extras.AddRange(new[]
            {
                new Extra { ExtraName = "Petit-déjeuner buffet", ExtraDescription = "Accès complet au buffet continental et chaud.", ExtraPrice = 15 },
                new Extra { ExtraName = "Accès au spa", ExtraDescription = "Spa + Sauna + Hammam.", ExtraPrice = 30 },
                new Extra { ExtraName = "Parking sécurisé", ExtraDescription = "Place surveillée 24h/24.", ExtraPrice = 10 },
                new Extra { ExtraName = "Bouteille de champagne", ExtraDescription = "Servie en chambre à l'arrivée.", ExtraPrice = 45 },
                new Extra { ExtraName = "Décoration romantique", ExtraDescription = "Pétales + bougies LED.", ExtraPrice = 25 },
                new Extra { ExtraName = "Lit bébé", ExtraDescription = "Ajout d'un lit bébé.", ExtraPrice = 0 },
                new Extra { ExtraName = "Arrivée anticipée", ExtraDescription = "Check-in dès 10h.", ExtraPrice = 20 },
                new Extra { ExtraName = "Départ tardif", ExtraDescription = "Check-out jusqu'à 16h.", ExtraPrice = 20 },
                new Extra { ExtraName = "Service de blanchisserie", ExtraDescription = "Lavage + repassage.", ExtraPrice = 12 },
                new Extra { ExtraName = "Service en chambre", ExtraDescription = "Repas livré en chambre.", ExtraPrice = 8 },
            });

            context.SaveChanges();
        }
    }
}
