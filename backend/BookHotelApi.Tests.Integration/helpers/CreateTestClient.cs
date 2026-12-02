using System.Net.Http.Headers;
using BookHotelApi.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using RoomBookingApi;
using Microsoft.Extensions.DependencyInjection.Extensions;
using BookHotelApi.Services;
using BookHotelApi.Services.Interface;

namespace BookHotel.IntegrationTests.Helpers;

public static class TestClientHelper
{
    /// <summary>
    /// Crée un HttpClient isolé pour un test, avec DbContext injecté et authentification de test.
    /// </summary>
    public static HttpClient CreateTestClient(BookHotelApiContext context)
    {
        // Variables d'environnement nécessaires pour le serveur
        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Test");
        Environment.SetEnvironmentVariable("FRONTEND_URL", "/");
        Environment.SetEnvironmentVariable("BACKEND_ANALYSES_URL", "http://book-hotel--back--analyses:8081/");

        // IMPORTANT : récupère la connection string depuis le DbContext du test
        Environment.SetEnvironmentVariable("DEFAULT_CONNECTION", context.Database.GetConnectionString());

        Environment.SetEnvironmentVariable("JWT_ISSUER", "BookHotel.Tests.Integration");
        Environment.SetEnvironmentVariable("JWT_AUDIENCE", "BookHotel.Tests");
        Environment.SetEnvironmentVariable("JWT_KEY", "nB6upkuwSiXqeydsDVxGMERVMOD7VnBmbc0YXWyegyi");

        Environment.SetEnvironmentVariable("STRIPE_SECRET_KEY", "pk_test_stripe");
        Environment.SetEnvironmentVariable("STRIPE_PUBLISHABLE_KEY", "pk_test_stripe");

        var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Supprime l'ancien DbContext si existant
                    services.RemoveAll<BookHotelApiContext>();

                    services.AddSingleton(new TestUserContext
                    {
                        UserId = context.Users.First().UserId,
                        RoleName = context.Roles.First(r => r.RoleId == context.Users.First().UserRoleId).RoleName
                    });

                    // Ajoute le DbContext du test
                    services.AddDbContext<BookHotelApiContext>(options =>
                        options.UseNpgsql(context.Database.GetConnectionString()));


                    // Auth de test
                    services.AddAuthentication("Test")
                            .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", _ => { });


                    // Supprime l'ancien IStripeService
                    services.RemoveAll<StripeService>();
                    // Ajoute le Stripe du test
                    services.AddSingleton<IStripeService, FakeStripeService>();

                });
            });

        var client = factory.CreateClient();

        // Fake du token
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Test");

        return client;
    }
}