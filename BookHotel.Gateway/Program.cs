using System.Security.Cryptography;
using System.Threading.RateLimiting;
using System.Text;
using BookHotelGateway.Middlewares;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.OpenApi.Models;

namespace BookHotelGateway
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.Error.WriteLine("Gateway start");

            try
            {
                // --- Frontend ---
                var frontendUrl = Environment.GetEnvironmentVariable("FRONTEND_URL");
                if (string.IsNullOrWhiteSpace(frontendUrl))
                    throw new InvalidOperationException("La variable FRONTEND_URL est manquante.");

                var builder = WebApplication.CreateBuilder(args);

                builder.Services.AddReverseProxy()
                    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

                builder.Services.AddHealthChecks();

                // Rate Limite (100/minute/personne)
                builder.Services.AddRateLimiter(options =>
                {
                    options.RejectionStatusCode = 429;

                    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                    {
                        var userIp = httpContext.User.Identity?.Name
                                ?? httpContext.Connection.RemoteIpAddress?.ToString()
                                ?? "anonymous";

                        // Hachage pour anonymiser
                        using var sha256 = SHA256.Create();
                        var hash = Convert.ToBase64String(sha256.ComputeHash(Encoding.UTF8.GetBytes(userIp)));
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
                });

                // CORS
                builder.Services.AddCors(options =>
                {
                    options.AddPolicy("AllowFrontend", policy =>
                    {
                        policy.WithOrigins(frontendUrl)
                            .AllowAnyMethod()
                            .AllowAnyHeader();
                    });
                });

                // --- Build app ---
                var app = builder.Build();

                // --- Rate Limiter ---
                app.UseRateLimiter();

                app.MapHealthChecks("/health");

                // --- Swagger ---
                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI(setup =>
                    {
                        setup.SwaggerEndpoint("/swagger/v1/swagger.json", "Book Hotel Gateway V1");
                    });
                }

                // --- Security Headers ---
                app.Use(async (context, next) =>
                {
                    context.Response.Headers.Append("X-Frame-Options", "DENY");
                    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
                    context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");
                    context.Response.Headers.Append("Referrer-Policy", "no-referrer");
                    await next();
                });

                // --- CORS ---
                app.UseCors("AllowFrontend");

                app.UseHttpsRedirection();
                app.UseRouting();

                // --- Middleware ---
                app.UseMiddleware<ExceptionMiddleware>();

                // --- Reverse Proxy ---
                app.MapReverseProxy();

                // --- Run ---
                app.Run();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Gateway failed unexpectedly:");
                Console.Error.WriteLine(ex);
                Environment.Exit(1);
            }
        }
    }
}
