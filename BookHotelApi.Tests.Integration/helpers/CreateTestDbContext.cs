using BookHotelApi.Data;
using BookHotelApi.Models;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace BookHotel.IntegrationTests.Helpers;

/// <summary>
/// Fournit un DbContext isolé et un container PostgreSQL par fichier de test.
/// </summary>
public class TestDbFixture : IAsyncDisposable
{
    private readonly PostgreSqlContainer _postgresContainer;
    public BookHotelApiContext Context { get; private set; } = null!;


    public TestDbFixture()
    {
        // On initialise le container ici
        _postgresContainer = new PostgreSqlBuilder()
            .WithDatabase($"testdb_{Guid.NewGuid()}")
            .WithUsername("test_user")
            .WithPassword("test_password")
            .Build();
    }

    public async Task InitializeAsync()
    {
        await _postgresContainer.StartAsync();

        var options = new DbContextOptionsBuilder<BookHotelApiContext>()
            .UseNpgsql(_postgresContainer.GetConnectionString())
            .Options;

        Context = new BookHotelApiContext(options);
        await Context.Database.EnsureCreatedAsync();

        // Seed minimal
        Context.Roles.AddRange(new[]
        {
            new Role { RoleName = "Administrateur" },
            new Role { RoleName = "Responsable" },
            new Role { RoleName = "Utilisateur" }
        });

        Context.Users.Add(new User
        {
            UserLastname = "User Test Lastname",
            UserFirstname = "User Test Firstname",
            UserEmail = "user@test.fr",
            UserPassword = "testpassword",
            UserRoleId = 1
        });

        await Context.SaveChangesAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await Context.DisposeAsync();
        await _postgresContainer.StopAsync();
        await _postgresContainer.DisposeAsync();
    }
}
