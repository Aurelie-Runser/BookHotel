using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using BookHotelApi.Data;
using BookHotelApi.Models;

[CollectionDefinition("Database")]
public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
{
    // Cette classe n'a pas de code, elle est juste un marqueur pour la collection
}

public class DatabaseFixture : IAsyncLifetime
{
    public string? _connectionString { get; private set; }

    public BookHotelApiContext? _bookHotelApiContext { get; private set; }

    private PostgreSqlContainer? _postgresContainer;

    public async Task InitializeAsync()
    {
        var dbName = $"testdb_{Guid.NewGuid()}";
        var POSTGRES_USER = Environment.GetEnvironmentVariable("POSTGRES_USER");
        var POSTGRES_PASSWORD = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD");
        var isCi = Environment.GetEnvironmentVariable("CI") == "true";

        if (isCi)
        {
            _connectionString = $"Host=postgres;Port=5432;Database={dbName};Username={POSTGRES_USER};Password={POSTGRES_PASSWORD}";
        }
        else
        {

            _postgresContainer = new PostgreSqlBuilder()
                .WithDatabase(dbName)
                .WithUsername("test_user")
                .WithPassword("test_password")
                .Build();

            await _postgresContainer.StartAsync();

            _connectionString = _postgresContainer.GetConnectionString();
        }

        var options = new DbContextOptionsBuilder<BookHotelApiContext>()
            .UseNpgsql(_connectionString)
            .Options;

        _bookHotelApiContext = new BookHotelApiContext(options);
        await _bookHotelApiContext.Database.EnsureDeletedAsync();
        await _bookHotelApiContext.Database.EnsureCreatedAsync();

        if (!await _bookHotelApiContext.Roles.AnyAsync())
        {
            var roles = new List<Role>
            {
                new Role { RoleName = "Utilisateur" },
                new Role { RoleName = "Responsable" },
                new Role { RoleName = "Administrateur" },
            };

            _bookHotelApiContext.Roles.AddRange(roles);
            await _bookHotelApiContext.SaveChangesAsync();
        }
    }

    public async Task DisposeAsync()
    {
        if (_postgresContainer != null)
        {
            await _postgresContainer.StopAsync();
        }
    }
}