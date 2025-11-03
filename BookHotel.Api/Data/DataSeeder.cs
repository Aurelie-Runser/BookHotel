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
    }
}