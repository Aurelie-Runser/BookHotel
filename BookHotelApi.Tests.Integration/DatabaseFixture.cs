using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using BookHotelApi.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using RoomBookingApi;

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

    public HttpClient _client { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        // Création BDD de Test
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

        // Initialisation des variables
        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Test");
        Environment.SetEnvironmentVariable("CORS_URL_AUTHORIZE", "/");
        Environment.SetEnvironmentVariable("SERVICE_ANALYSES_URL", "http://book-hotel--back--analyses:8081/");
        Environment.SetEnvironmentVariable("DEFAULT_CONNECTION", _connectionString);
        Environment.SetEnvironmentVariable("JWT_ISSUER", "BookHotel.Tests.Integration");
        Environment.SetEnvironmentVariable("JWT_AUDIENCE", "JWT_AUDIENCE_TESTS");
        Environment.SetEnvironmentVariable("JWT_KEY", "JWT_KEY_TESTS");

        // Initialisation du Serveur (lance BookHotel.Api/Programs.cs)
        var factory = new WebApplicationFactory<Program>();

        _client = factory.CreateClient();
    }

    public async Task DisposeAsync()
    {
        if (_postgresContainer != null)
        {
            await _postgresContainer.StopAsync();
        }
    }

}