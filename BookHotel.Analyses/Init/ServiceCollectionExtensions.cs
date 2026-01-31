using Microsoft.EntityFrameworkCore;
// using Microsoft.OpenAnalyses.Models;
using System.Text;
using BookHotelAnalyses.Data;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace BookHotelAnalyses.Init
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAppServices(
            this IServiceCollection services,
            string connectionString
        )
        {
            // DbContext
            services.AddDbContext<BookHotelAnalysesContext>(options =>
                options.UseNpgsql(connectionString));

            // Dépendances métier (Repo & Services)
            // services.AddScoped<RoleRepo>();
            // services.AddScoped<UserRepo>();
            // services.AddScoped<ExtraRepo>();
            // services.AddScoped<RoomRepo>();
            // services.AddScoped<BookingRepo>();
            // services.AddScoped<AssociateRepo>();

            // services.AddScoped<RoleService>();
            // services.AddScoped<UserService>();
            // services.AddScoped<ExtraService>();
            // services.AddScoped<RoomService>();
            // services.AddScoped<BookingService>();
            // services.AddScoped<AssociateService>();

            services.AddHealthChecks();

            // Rate Limite (100/minute/personne)
            // services.AddRateLimiter(options =>
            // {
            //     options.RejectionStatusCode = 429;

            //     options.AddFixedWindowLimiter("authLimiter", opt =>
            //         {
            //             opt.PermitLimit = 5;
            //             opt.Window = TimeSpan.FromMinutes(1);
            //             opt.QueueLimit = 0;
            //             opt.AutoReplenishment = true;
            //         });

            //     options.AddFixedWindowLimiter("bookingLimiter", opt =>
            //         {
            //             opt.PermitLimit = 3;
            //             opt.Window = TimeSpan.FromHours(1);
            //             opt.QueueLimit = 0;
            //             opt.AutoReplenishment = true;
            //         });
            // });

            // services.AddAuthorization();

            // Contrôleurs
            services.AddControllers();

            // Swagger
            // services.AddEndpointsAnalysesExplorer();
            // services.AddSwaggerGen(opt =>
            //     {
            //         opt.SwaggerDoc("v1", new OpenAnalysesInfo
            //         {
            //             Version = "v1",
            //             Title = "Book Hotel - Analyses"
            //         });
            //         opt.AddSecurityDefinition("Bearer", new OpenAnalysesSecurityScheme
            //         {
            //             Name = "Authorization",
            //             Type = SecuritySchemeType.Http,
            //             Scheme = "bearer",
            //             BearerFormat = "JWT",
            //             In = ParameterLocation.Header,
            //             Description = "Entrez le token JWT obtenu grâce au endpoint POST /user/login"
            //         });
            //         opt.AddSecurityRequirement(new OpenAnalysesSecurityRequirement
            //         {
            //             {
            //                 new OpenAnalysesSecurityScheme
            //                 {
            //                     Reference = new OpenAnalysesReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            //                 },
            //                 new List<string>()
            //             }
            //         });
            //     });

            return services;
        }
    }
}
