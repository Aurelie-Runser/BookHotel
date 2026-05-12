using BookHotelApi.Data;
using BookHotelApi.Models;
using DotNet.Testcontainers.Builders;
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

    public User TestUser { get; private set; } = null!;
    public Role AdminRole { get; private set; } = null!;


    public TestDbFixture()
    {
        // On initialise le container ici
        _postgresContainer = new PostgreSqlBuilder()
            .WithDatabase($"testdb_{Guid.NewGuid()}")
            .WithUsername("test_user")
            .WithPassword("test_password")
            .WithCleanUp(true)
            .WithWaitStrategy(
                Wait.ForUnixContainer()
                    .UntilPortIsAvailable(5432)
            )
            .Build();
    }

    public async Task InitializeAsync()
    {
        await _postgresContainer.StartAsync(CancellationToken.None);

        var conn = _postgresContainer.GetConnectionString();
        Console.WriteLine(conn);

        var options = new DbContextOptionsBuilder<BookHotelApiContext>()
            .UseNpgsql(_postgresContainer.GetConnectionString())
            .Options;

        Context = new BookHotelApiContext(options);
        await Context.Database.EnsureCreatedAsync(new CancellationTokenSource(TimeSpan.FromSeconds(30)).Token);

        // Seed minimal
        AdminRole = new Role { RoleName = "Administrateur" };
        var managerRole = new Role { RoleName = "Responsable" };
        var userRole = new Role { RoleName = "Utilisateur" };

        Context.Roles.AddRange(AdminRole, managerRole, userRole);
        await Context.SaveChangesAsync();

        TestUser = new User
        {
            UserLastname = "User Test Lastname",
            UserFirstname = "User Test Firstname",
            UserEmail = "user@test.fr",
            UserPassword = BCrypt.Net.BCrypt.HashPassword("testpassword"),
            UserRoleId = AdminRole.RoleId
        };

        Context.Users.Add(TestUser);
        await Context.SaveChangesAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await Context.DisposeAsync();
        await _postgresContainer.StopAsync();
        await _postgresContainer.DisposeAsync();
    }
}
