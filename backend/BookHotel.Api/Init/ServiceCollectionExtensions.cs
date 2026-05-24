using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using BookHotelApi.Data;
using BookHotelApi.Repository.Interface;
using BookHotelApi.Repository;
using BookHotelApi.Services;
using BookHotelApi.Services.Interface;
using BookHotelApi.Utils;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Security.Cryptography;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace BookHotelApi.Init
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAppServices(
            this IServiceCollection services,
            string connectionString,
            string frontendUrl,
            string jwtIssuer,
            string jwtAudience,
            string jwtSecret,
            string backendAnalysesUrl
        )
        {
            // DbContext
            services.AddDbContext<BookHotelApiContext>(options =>
                options.UseNpgsql(connectionString));

            // Connection Service Analyses
            services.AddHttpClient("AnalysesClient", client =>
            {
                client.BaseAddress = new Uri(backendAnalysesUrl);
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            services.AddScoped<JwtService>();

            // Dépendances métier (Repo & Services)
            services.AddScoped<IRoleRepo, RoleRepo>();
            services.AddScoped<IUserRepo, UserRepo>();
            services.AddScoped<IExtraRepo, ExtraRepo>();
            services.AddScoped<IRoomRepo, RoomRepo>();
            services.AddScoped<IBookingRepo, BookingRepo>();
            services.AddScoped<IAssociateRepo, AssociateRepo>();

            services.AddScoped<RoleService>();
            services.AddScoped<UserService>();
            services.AddScoped<ExtraService>();
            services.AddScoped<RoomService>();
            services.AddScoped<BookingService>();
            services.AddScoped<IAssociateService, AssociateService>();
            services.AddScoped<AnalysesService>();
            services.AddScoped<IStripeService, StripeService>();

            // CORS
            services.AddCors(options =>
            {
                options.AddPolicy("AllowGateway", policy =>
                {
                    policy.WithOrigins(frontendUrl)
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            services.AddHealthChecks();

            // Cache In-Memory
            services.AddMemoryCache();

            // OpenTelemetry Tracing → Jaeger (OTLP)
            var otelEndpoint = Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT")
                               ?? "http://localhost:4317";

            services.AddOpenTelemetry()
                .ConfigureResource(resource => resource
                    .AddService("BookHotel.Api", serviceVersion: "1.0.0"))
                .WithTracing(tracing => tracing
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddOtlpExporter(opts =>
                    {
                        opts.Endpoint = new Uri(otelEndpoint);
                    }));

            // Rate Limite (100/minute/personne)
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = 429;

                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                {
                    var userId = httpContext.User.Identity?.Name
                            ?? httpContext.Connection.RemoteIpAddress?.ToString()
                            ?? "anonymous";

                    // Hachage pour anonymiser userId/IP
                    using var sha256 = SHA256.Create();
                    var hash = Convert.ToBase64String(sha256.ComputeHash(Encoding.UTF8.GetBytes(userId)));
                    var key = hash;

                    return RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: key,
                        factory: partition => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 100,            // 100 requêtes
                            Window = TimeSpan.FromMinutes(1), // par minute
                            QueueLimit = 0,
                            AutoReplenishment = true
                        });
                });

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

                        ValidIssuer = jwtIssuer,
                        ValidAudience = jwtAudience,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtSecret!)
                        ),

                        ClockSkew = TimeSpan.Zero
                    };
                });
            services.AddAuthorization();

            // Contrôleurs
            services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(new CleanStringJsonConverter());
                });

            // Swagger
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(opt =>
                {
                    opt.SwaggerDoc("v1", new OpenApiInfo
                    {
                        Version = "v1",
                        Title = "Book Hotel - API V1"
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
