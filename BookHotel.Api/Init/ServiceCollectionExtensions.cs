using BookHotelApi.Data;
using BookHotelApi.Repository;
using BookHotelApi.Services;
using Microsoft.EntityFrameworkCore;

namespace BookHotelApi.Init
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAppServices(this IServiceCollection services, string connectionString, string frontendUrl)
        {
            // DbContext
            services.AddDbContext<BookHotelApiContext>(options =>
                options.UseNpgsql(connectionString));

            // Dépendances métier (Repo & Services)
            services.AddScoped<RoleRepo>();
            services.AddScoped<UserRepo>();

            services.AddScoped<RoleService>();
            services.AddScoped<UserService>();

            // Contrôleurs
            services.AddControllers();

            // Swagger
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            // CORS
            services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.WithOrigins(frontendUrl)
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            return services;
        }
    }
}
