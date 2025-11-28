using BookHotelApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BookHotelApi.Data
{
    public static class DataSeeder
    {
        public static void SeedRoles(BookHotelApiContext context)
        {
            context.Database.Migrate();

            if (!context.Roles.Any())
            {
                var roles = new List<Role>
                {
                    new Role { RoleName = "Utilisateur" },
                    new Role { RoleName = "Responsable" },
                    new Role { RoleName = "Administrateur" }
                };

                context.Roles.AddRange(roles);
                context.SaveChanges();

                Console.WriteLine("Rôles initiaux créés dans la base de données.");
            }
            else
            {
                Console.WriteLine("La table Role contient déjà des données. Aucun ajout effectué.");
            }
        }

        public static void SeedAdminUser(BookHotelApiContext context)
        {
            var adminEmail = "admin@bookhotel.com";

            if (!context.Users.Any(u => u.UserEmail == adminEmail))
            {
                var adminRole = context.Roles.FirstOrDefault(r => r.RoleName == "Administrateur");
                if (adminRole == null)
                {
                    Console.WriteLine("Le rôle Administrateur n'existe pas. Impossible de créer l'utilisateur admin.");
                    return;
                }

                var adminUser = new User
                {
                    UserLastname = "Admin",
                    UserFirstname = "Super",
                    UserEmail = adminEmail,
                    UserPassword = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                    UserRoleId = adminRole.RoleId
                };

                context.Users.Add(adminUser);
                context.SaveChanges();

                Console.WriteLine($"Compte administrateur créé : {adminEmail}");
                Console.WriteLine("Mot de passe par défaut : Admin123!");
            }
            else
            {
                Console.WriteLine("Un compte admin existe déjà.");
            }
        }
    }
}