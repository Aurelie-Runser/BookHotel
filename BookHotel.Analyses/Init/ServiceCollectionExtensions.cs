using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Text;
using BookHotelAnalyses.Data;
using BookHotelAnalyses.Repository;
using BookHotelAnalyses.Services;
using BookHotelAnalyses.SoapContracts;
using BookHotelAnalyses.SoapServices;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using SoapCore;

namespace BookHotelAnalyses.Init
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAppServices(
            this IServiceCollection services,
            string connectionString,
            string gatewaydUrl
        )
        {
            // DbContext
            services.AddDbContext<BookHotelAnalysesContext>(options =>
                options.UseNpgsql(connectionString));

            // Dépendances métier (Repo & Services)
            services.AddScoped<RevenueMonthlyRepo>();

            services.AddScoped<RevenueMonthlyService>();

            services.AddScoped<IAnalysesService, AnalysesService>();

            // CORS
            services.AddCors(options =>
            {
                options.AddPolicy("AllowGateway", policy =>
                {
                    policy.WithOrigins(gatewaydUrl)
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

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

            services.AddSoapCore();

            // Swagger
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(opt =>
                {
                    opt.SwaggerDoc("v1", new OpenApiInfo
                    {
                        Version = "v1",
                        Title = "Book Hotel - Analyses V1"
                    });
                    opt.AddServer(new OpenApiServer
                    {
                        Url = gatewaydUrl + "/analyses",
                        Description = "Through API Gateway"
                    });

                    opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                    {
                        Name = "Authorization",
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header,
                        Description = "Entrez le token JWT obtenu grâce au endpoint POST api/user/login"
                    });
                    opt.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                            },
                            new List<string>()
                        }
                    });
                });

            return services;
        }
    }
}
