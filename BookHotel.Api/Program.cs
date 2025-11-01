using BookHotelApi.Data;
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

                var connectionString = Environment.GetEnvironmentVariable("DEFAULT_CONNECTION");

                if (string.IsNullOrEmpty(connectionString))
                {
                    Console.Error.WriteLine("La variable d'environnement DEFAULT_CONNECTION n'est pas définie.");
                    Environment.Exit(1);
                }

                // Ajouter les services nécessaires
                builder.Services.AddControllers();

                builder.Services.AddDbContext<BookHotelApiContext>(options =>
                    options.UseNpgsql(connectionString));

                builder.Services.AddEndpointsApiExplorer();
                builder.Services.AddSwaggerGen();

                builder.Services.AddCors(options =>
                {
                    options.AddPolicy("AllowAll", policy =>
                    {
                        policy.AllowAnyOrigin()
                              .AllowAnyMethod()
                              .AllowAnyHeader();
                    });
                });

                var app = builder.Build();

                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI();
                }

                app.UseCors("AllowAll");
                app.UseHttpsRedirection();

                // Mapper tous les contrôleurs
                app.MapControllers();

                // Effectue les migrations s'il y en a
                using (var scope = app.Services.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<BookHotelApiContext>();
                    dbContext.Database.Migrate();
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