using BookHotelApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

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

            var admin_lastname = Environment.GetEnvironmentVariable("DEFAULT_USER_LASTNAME");
            var admin_firstname = Environment.GetEnvironmentVariable("DEFAULT_USER_FIRSTNAME");
            var admin_email = Environment.GetEnvironmentVariable("DEFAULT_USER_EMAIL");
            var admin_password = Environment.GetEnvironmentVariable("DEFAULT_USER_PASSWORD");
            
            if (!context.Users.Any(u => u.UserEmail == admin_email) &&
                !admin_lastname.IsNullOrEmpty() &&
                !admin_firstname.IsNullOrEmpty() &&
                !admin_email.IsNullOrEmpty() &&
                !admin_password.IsNullOrEmpty()
            )
            {
                var adminRole = context.Roles.FirstOrDefault(r => r.RoleName == "Administrateur");
                if (adminRole == null)
                {
                    Console.WriteLine("Le rôle Administrateur n'existe pas. Impossible de créer l'utilisateur admin.");
                    return;
                }

                var adminUser = new User
                {
                    UserLastname = admin_lastname!,
                    UserFirstname = admin_firstname!,
                    UserEmail = admin_email!,
                    UserPassword = BCrypt.Net.BCrypt.HashPassword(admin_password),
                    UserRoleId = adminRole.RoleId
                };

                context.Users.Add(adminUser);
                context.SaveChanges();

                Console.WriteLine($"Compte administrateur créé !");
            }
            else
            {
                Console.WriteLine("Un compte admin existe déjà.");
            }
        }
    }
}