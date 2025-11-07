using BookHotelApi.Data;
using BookHotelApi.Init;
using BookHotelApi.Middlewares;
using Microsoft.EntityFrameworkCore;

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

                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI();
                }

                app.UseMiddleware<ExceptionMiddleware>();

                app.UseCors("AllowFrontend");
                app.UseHttpsRedirection();
                app.UseAuthentication();
                app.UseAuthorization();
                app.MapControllers();

                // --- Effectue les migrations s'il y en a ---
                using (var scope = app.Services.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<BookHotelApiContext>();
                    DataSeeder.SeedRoles(dbContext);
                    DataSeeder.SeedRooms(dbContext);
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