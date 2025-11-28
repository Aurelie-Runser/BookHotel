using System.Security.Cryptography;
using BookHotelApi.Data;
using BookHotelApi.Init;
using BookHotelApi.Middlewares;
using Microsoft.AspNetCore.Builder;
using Prometheus;

namespace RoomBookingApi
{
    internal class Program
    {
        private static void Main(string[] args)
        {

            try
            {
                // var key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
                // Console.WriteLine(key);

                var builder = WebApplication.CreateBuilder(args);

                // --- Chargement des variables d'environnement ---
                var appConfig = AppConfiguration.LoadFromEnvironment();

                // --- Ajout des services ---
                builder.Services.AddAppServices(appConfig.ConnectionString, appConfig.FrontendUrl);

                // --- Build app ---
                var app = builder.Build();
                
                app.UseHttpMetrics(); 

                app.UseExceptionMiddleware();

                app.UseRateLimiter();

                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI();
                }

                app.UseExceptionMiddleware();

                app.Use(async (context, next) =>
                {
                    context.Response.Headers.Append("X-Frame-Options", "DENY");
                    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
                    context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");
                    context.Response.Headers.Append("Referrer-Policy", "no-referrer");
                    await next();
                });

                app.UseCors("AllowFrontend");
                
                app.UseHttpsRedirection();
                app.UseRouting();

                app.UseAuthentication();
                app.UseAuthorization();
                app.UseUserExistenceMiddleware(); 

                app.Use(async (context, next) =>
                {
                    if (context.Request.Path.StartsWithSegments("/metrics"))
                    {
                        var authHeader = context.Request.Headers["Authorization"].ToString();
                        if (authHeader != "Bearer " + Environment.GetEnvironmentVariable("PROMETHEUS_KEY"))
                        {
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            await context.Response.WriteAsync("Unauthorized");
                            return;
                        }
                    }
                    await next();
                });
                app.MapMetrics();

                app.MapControllers();

                // --- Effectue les migrations s'il y en a ---
                using (var scope = app.Services.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<BookHotelApiContext>();
                    DataSeeder.SeedRoles(dbContext);
                    DataSeeder.SeedAdminUser(dbContext);
                }

                app.Run();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Application failed unexpectedly:");
                Console.Error.WriteLine(ex);

                Environment.Exit(1);
            }

        }
    }
}