using BookHotelApi.Data;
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

                var connectionString = Environment.GetEnvironmentVariable("DEFAULT_CONNECTION");
                var scalingoPostgresqlUrl = Environment.GetEnvironmentVariable("SCALINGO_POSTGRESQL_URL");

                if (!string.IsNullOrWhiteSpace(scalingoPostgresqlUrl))
                {
                    var scalingoPostgresqlUri = new Uri(scalingoPostgresqlUrl);
                    var scalingoUserInfo = scalingoPostgresqlUri.UserInfo.Split(':');

                    var connectionStringScalingo = $"Host={scalingoPostgresqlUri.Host};Port={scalingoPostgresqlUri.Port};Database={scalingoPostgresqlUri.AbsolutePath.TrimStart('/')};Username={scalingoUserInfo[0]};Password={scalingoUserInfo[1]};SslMode=Prefer";

                    connectionString = connectionStringScalingo;
                }

                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    Console.Error.WriteLine("La variable d'environnement DEFAULT_CONNECTION ou SCALINGO_POSTGRESQL_URL n'est pas définie.");
                    Environment.Exit(1);
                }

                var frontendUrl = Environment.GetEnvironmentVariable("FRONTEND_URL");
                if (string.IsNullOrWhiteSpace(frontendUrl))
                {
                    Console.Error.WriteLine("La variable frontendUrl n'est pas définie.");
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
                    options.AddPolicy("AllowFrontend", policy =>
                    {
                        policy.WithOrigins(frontendUrl)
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

                app.UseMiddleware<ExceptionMiddleware>();
                app.UseCors("AllowFrontend");
                app.UseHttpsRedirection();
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