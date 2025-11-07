using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using BookHotelApi.Data;
using BookHotelApi.Repository;
using BookHotelApi.Services;

namespace BookHotelApi.Init
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAppServices(
            this IServiceCollection services,
            string connectionString,
            string frontendUrl
        )
        {
            // DbContext
            services.AddDbContext<BookHotelApiContext>(options =>
                options.UseNpgsql(connectionString));

            // Dépendances métier (Repo & Services)
            services.AddScoped<RoleRepo>();
            services.AddScoped<UserRepo>();
            services.AddScoped<ExtraRepo>();
            services.AddScoped<RoomRepo>();
            services.AddScoped<BookingRepo>();

            services.AddScoped<RoleService>();
            services.AddScoped<UserService>();
            services.AddScoped<ExtraService>();
            services.AddScoped<RoomService>();
            services.AddScoped<BookingService>();

            // JWT
            services.AddSingleton<JwtService>();

            // Configuration du Token
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    var provider = services.BuildServiceProvider();
                    var config = provider.GetRequiredService<IConfiguration>();
                    var key = config["Jwt:Key"]!;
                    var issuer = config["Jwt:Issuer"]!;

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = issuer,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
                    };
                });

            services.AddAuthorization();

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

            // Contrôleurs
            services.AddControllers();

            // Swagger
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(opt =>
                {
                    opt.SwaggerDoc("v1", new OpenApiInfo
                    {
                        Version = "v1",
                        Title = "Book Hotel API"
                    });
                    opt.AddSecurityDefinition("UserId", new OpenApiSecurityScheme
                    {
                        Name = "UserId",
                        Type = SecuritySchemeType.ApiKey,
                        In = ParameterLocation.Header,
                        Description = "Entrez simplement l'ID utilisateur (ex: 1)"
                    });
                    opt.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "UserId"
                                }
                            },
                            new List<string>()
                        }
                    });
                });

            return services;
        }
    }
}
