using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using BookHotelApi.Data;
using BookHotelApi.Repository;
using BookHotelApi.Services;
using BookHotelApi.Utils;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace BookHotelApi.Init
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
            services.AddDbContext<BookHotelApiContext>(options =>
                options.UseNpgsql(connectionString));

            // Dépendances métier (Repo & Services)
            services.AddScoped<RoleRepo>();
            services.AddScoped<UserRepo>();
            services.AddScoped<ExtraRepo>();
            services.AddScoped<RoomRepo>();
            services.AddScoped<BookingRepo>();
            services.AddScoped<AssociateRepo>();

            services.AddScoped<JwtService>();

            services.AddScoped<RoleService>();
            services.AddScoped<UserService>();
            services.AddScoped<ExtraService>();
            services.AddScoped<RoomService>();
            services.AddScoped<BookingService>();
            services.AddScoped<AssociateService>();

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
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = 429;

                options.AddFixedWindowLimiter("authLimiter", opt =>
                    {
                        opt.PermitLimit = 5;
                        opt.Window = TimeSpan.FromMinutes(1);
                        opt.QueueLimit = 0;
                        opt.AutoReplenishment = true;
                    });

                options.AddFixedWindowLimiter("bookingLimiter", opt =>
                    {
                        opt.PermitLimit = 3;
                        opt.Window = TimeSpan.FromHours(1);
                        opt.QueueLimit = 0;
                        opt.AutoReplenishment = true;
                    });
            });

            // Gestion Authentification via le token
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER"),
                        ValidAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE"),
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT_KEY")!)
                        ),

                        ClockSkew = TimeSpan.Zero
                    };
                });
            services.AddAuthorization();

            // Contrôleurs
            services.AddControllers();

            // Swagger
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(opt =>
                {
                    opt.SwaggerDoc("v1", new OpenApiInfo
                    {
                        Version = "v1",
                        Title = "Book Hotel - API V1"
                    });
                    opt.AddServer(new OpenApiServer
                    {
                        Url = gatewaydUrl + "/api",
                        Description = "Through API Gateway"
                    });
                    opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                    {
                        Name = "Authorization",
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header,
                        Description = "Entrez le token JWT obtenu grâce au endpoint POST /user/login"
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
