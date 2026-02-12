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
            SeedBookings(context);
        }

        private static void SeedRoles(BookHotelApiContext context)
        {
            if (context.Roles.Any()) return;

            context.Roles.AddRange(new[]
            {
                new Role { RoleName = "Administrateur" },
                new Role { RoleName = "Responsable" },
                new Role { RoleName = "Utilisateur" }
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
                new Room { RoomName = "Chambre 1", RoomDescription = "Chambre cosy pour 2 personnes", RoomPrice = 100, RoomCapacity = 2, RoomStar = 2, RoomIsOpen = true },
                new Room { RoomName = "Chambre 2", RoomDescription = "Chambre double supérieure", RoomPrice = 200, RoomCapacity = 3, RoomStar = 3, RoomIsOpen = true },
                new Room { RoomName = "Chambre 3", RoomDescription = "Suite familiale", RoomPrice = 350, RoomCapacity = 5, RoomStar = 4, RoomIsOpen = true },
                new Room { RoomName = "Chambre 4", RoomDescription = "Chambre simple économique", RoomPrice = 80, RoomCapacity = 1, RoomStar = 2, RoomIsOpen = true },
                new Room { RoomName = "Chambre 5", RoomDescription = "Suite romantique", RoomPrice = 400, RoomCapacity = 2, RoomStar = 5, RoomIsOpen = true },
                new Room { RoomName = "Chambre 6", RoomDescription = "Suite luxe avec vue", RoomPrice = 500, RoomCapacity = 4, RoomStar = 5, RoomIsOpen = true },
                new Room { RoomName = "Chambre 7", RoomDescription = "Suite familiale", RoomPrice = 400, RoomCapacity = 6, RoomStar = 5, RoomIsOpen = false }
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

        private static void SeedBookings(BookHotelApiContext context)
        {
            if (context.Bookings.Any()) return;

            var users = context.Users.ToList();
            if (!users.Any()) return;

            var rooms = context.Rooms.ToList();
            var extras = context.Extras.ToList();
            var rand = new Random();

            var bookings = new List<Booking>();

            for (int i = 0; i < 30; i++) // 30 réservations
            {
                var user = users[rand.Next(users.Count)];
                var room = rooms[rand.Next(rooms.Count)];

                // Dates aléatoires sur les 90 prochains jours
                var start = DateOnly.FromDateTime(DateTime.Today.AddDays(rand.Next(90)));
                var length = rand.Next(1, 7); // 1 à 6 nuits
                var end = start.AddDays(length);

                // 0 à 3 extras aléatoires
                var bookingExtras = extras.OrderBy(e => rand.Next()).Take(rand.Next(0, 4))
                                        .Select(e => new Associate { AssociateExtraId = e.ExtraId })
                                        .ToList();

                bookings.Add(new Booking
                {
                    BookingUserId = user.UserId,
                    BookingRoomId = room.RoomId,
                    BookingStartDate = start,
                    BookingEndDate = end,
                    Associates = bookingExtras
                });
            }

            context.Bookings.AddRange(bookings);
            context.SaveChanges();
        }

    }
}
