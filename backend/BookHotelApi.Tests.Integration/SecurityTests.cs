using Microsoft.EntityFrameworkCore;
using BookHotelApi.Data;
using BookHotelApi.DTOs;
using System.Net;
using System.Net.Http.Json;
using BookHotel.IntegrationTests.Helpers;
using BookHotelApi.Models;

namespace BookHotel.IntegrationTests;

public class SecurityTests : IAsyncLifetime
{
    private TestDbFixture _fixture = new();
    private HttpClient _client = null!;
    private BookHotelApiContext _context = null!;
    private User _user = null!;

    public async Task InitializeAsync()
    {
        await _fixture.InitializeAsync();

        _context = _fixture.Context;
        _client = TestClientHelper.CreateTestClient(_context);

        _user = _fixture.TestUser;

    }

    public async Task DisposeAsync()
    {
        await _fixture.DisposeAsync();
        _client.Dispose();
    }

    public static IEnumerable<object[]> EndpointsUserCannotAccess =>
    new List<object[]>
    {
        new object[] { "GET", "/admin/users" },
        new object[] { "PUT", "/admin/users" },
        new object[] { "GET", "/analyses/revenues-monthly" },
        new object[] { "GET", "/analyses/rooms-booked-monthly" },
        new object[] { "GET", "/analyses/extras-selected-monthly" },
        new object[] { "GET", "/analyses/extras-booked-monthly" },
        new object[] { "GET", "/analyses/all" },
        new object[] { "POST", "/extra" },
        new object[] { "PUT", "/extra/1" },
        new object[] { "DELETE", "/extra/1" },
        new object[] { "POST", "/room" },
        new object[] { "PUT", "/room/1" },
        new object[] { "DELETE", "/room/1" },
    };
    [Theory]
    [MemberData(nameof(EndpointsUserCannotAccess))]
    public async Task UserCannotAccessProtectedEndpoints(string method, string route)
    {
        // Arrange
        var roleUser = _context.Roles.First(r => r.RoleName == "Utilisateur");
        _user.UserRoleId = roleUser.RoleId;

        await _context.SaveChangesAsync();
        
        HttpResponseMessage response;

        // Act
        switch (method.ToUpper())
        {
            case "GET":
                response = await _client.GetAsync(route);
                break;

            case "POST":
                response = await _client.PostAsync(route, null);
                break;

            case "PUT":
                response = await _client.PutAsync(route, null);
                break;

            case "DELETE":
                response = await _client.DeleteAsync(route);
                break;

            default:
                throw new ArgumentException($"Méthode HTTP non supportée : {method}");
        }

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    public static IEnumerable<object[]> EndpointsResponsableCannotAccess =>
    new List<object[]>
    {
        new object[] { "GET", "/admin/users" },
        new object[] { "PUT", "/admin/users" },
    };
    [Theory]
    [MemberData(nameof(EndpointsResponsableCannotAccess))]
    public async Task ResponsableCannotAccessProtectedEndpoints(string method, string route)
    {

        // Arrange
        var roleUser = _context.Roles.First(r => r.RoleName == "Responsable");
        _user.UserRoleId = roleUser.RoleId;

        await _context.SaveChangesAsync();

        HttpResponseMessage response;

        // Act
        switch (method.ToUpper())
        {
            case "GET":
                response = await _client.GetAsync(route);
                break;

            case "POST":
                response = await _client.PostAsync(route, null);
                break;

            case "PUT":
                response = await _client.PutAsync(route, null);
                break;

            case "DELETE":
                response = await _client.DeleteAsync(route);
                break;

            default:
                throw new ArgumentException($"Méthode HTTP non supportée : {method}");
        }

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

}