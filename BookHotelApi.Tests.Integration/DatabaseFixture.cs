using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using BookHotelApi.Data;
using Microsoft.AspNetCore.Mvc.Testing;

using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using System.IdentityModel.Tokens.Jwt;
using BookHotelApi.Models;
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

        // Initialisation BDD
        _bookHotelApiContext.Roles.AddRange(new[]
        {
            new Role { RoleName = "Administrateur" },
            new Role { RoleName = "Responsable" },
            new Role { RoleName = "Utilisateur" }
        });

        _bookHotelApiContext.Users.Add(new User
        {
            UserLastname = "User Test Lastname",
            UserFirstname = "User Test Firstname",
            UserEmail = "user@test.fr",
            UserPassword = "testpassword",
            UserRoleId = 1
        });
        _bookHotelApiContext.SaveChanges();

        // Initialisation des variables
        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Test");
        Environment.SetEnvironmentVariable("CORS_URL_AUTHORIZE", "/");
        Environment.SetEnvironmentVariable("SERVICE_ANALYSES_URL", "http://book-hotel--back--analyses:8081/");
        Environment.SetEnvironmentVariable("DEFAULT_CONNECTION", _connectionString);
        Environment.SetEnvironmentVariable("JWT_ISSUER", "BookHotel.Tests.Integration");
        Environment.SetEnvironmentVariable("JWT_AUDIENCE", "JWT_AUDIENCE_TESTS");
        Environment.SetEnvironmentVariable("JWT_KEY", "JWT_KEY_TESTS");

        // Initialisation du Serveur (lance BookHotel.Api/Programs.cs)
        var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    services.AddAuthentication("Test")
                        .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                            "Test", options => { });
                });
            });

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


public class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public TestAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, "1"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Role, "Administrateur")
        };

        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, "Test");

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
