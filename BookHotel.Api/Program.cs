using System.Security.Cryptography;
using BookHotelApi.Data;
using BookHotelApi.Init;
using BookHotelApi.Utils;
using BookHotelApi.Middlewares;
using Microsoft.AspNetCore.Builder;
using Prometheus;

namespace RoomBookingApi
{
    public partial class Program
    {
        public static void Main(string[] args)
        {

            Console.Error.WriteLine("Api start");

            try
            {
                var builder = WebApplication.CreateBuilder(args);

                // --- Chargement des variables d'environnement ---
                var appConfig = AppConfiguration.LoadFromEnvironment();

                // --- Ajout des services ---
                builder.Services.AddAppServices(appConfig.ConnectionString, appConfig.corsUrlAuthorize, appConfig.jwtIssuer, appConfig.jwtAudience, appConfig.jwtSecret, appConfig.serviceAnalysesUrl);

                // --- Build app ---
                var app = builder.Build();

                app.Use(async (context, next) =>
                {
                    context.Response.Headers.Append("X-Frame-Options", "DENY");
                    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
                    context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");
                    context.Response.Headers.Append("Referrer-Policy", "no-referrer");
                    await next();
                });
                
                app.UseCors("AllowGateway");

                app.UseRouting();

                app.UseRateLimiter();

                app.UseAuthentication();
                app.UseAuthorization();

                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI(setup =>
                    {
                        setup.SwaggerEndpoint("/swagger/v1/swagger.json", "Book Hotel - API V1");
                    });
                }

                app.UseUserExistenceMiddleware();
                // app.UseExceptionMiddleware();

                app.MapHealthChecks("/health");

                app.UseHttpMetrics(); 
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
                if (!app.Environment.IsEnvironment("Test"))
                {
                    using (var scope = app.Services.CreateScope())
                    {
                        var dbContext = scope.ServiceProvider.GetRequiredService<BookHotelApiContext>();
                        DataSeeder.SeedAll(dbContext);
                    }
                }

                app.Run();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Api failed unexpectedly:");
                Console.Error.WriteLine(ex);

                Environment.Exit(1);
            }

        }
    }
}