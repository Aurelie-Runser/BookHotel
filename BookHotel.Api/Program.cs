using System.Security.Cryptography;
using BookHotelApi.Data;
using BookHotelApi.Init;
using BookHotelApi.Middlewares;

namespace RoomBookingApi
{
    internal class Program
    {
        private static void Main(string[] args)
        {

            try
            {
                var builder = WebApplication.CreateBuilder(args);

                // --- Chargement des variables d'environnement ---
                var appConfig = AppConfiguration.LoadFromEnvironment();

                // --- Ajout des services ---
                builder.Services.AddAppServices(appConfig.ConnectionString, appConfig.FrontendUrl);

                // --- Build app ---
                var app = builder.Build();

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
                
                app.UseAuthentication();
                app.UseAuthorization();

                app.UseUserExistenceMiddleware(); 

                app.MapControllers();

                // --- Effectue les migrations s'il y en a ---
                using (var scope = app.Services.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<BookHotelApiContext>();
                    DataSeeder.SeedRoles(dbContext);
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