using Microsoft.EntityFrameworkCore;
using BookHotelApi.Data;
using BookHotelApi.DTOs;
using System.Net.Http.Json;
using System.Net;
using System.Text.Json;
using BookHotel.IntegrationTests.Helpers;
using BookHotelApi.Models;
using Microsoft.IdentityModel.Tokens;

namespace BookHotel.IntegrationTests;

public class AdminTests : IAsyncLifetime
{
    private TestDbFixture _fixture = new();
    private HttpClient _client = null!;
    private BookHotelApiContext _context_api = null!;
    private User _user = null!;

    public async Task InitializeAsync()
    {
        await _fixture.InitializeAsync();
        _context_api = _fixture.Context;
        _client = TestClientHelper.CreateTestClient(_fixture.Context);
        _user = _fixture.TestUser;
    }

    public async Task DisposeAsync()
    {
        await _fixture.DisposeAsync();
        _client.Dispose();
    }

    [Fact]
    public async Task TestGetUsersAdmin()
    {
        // Initialisation
        DefaultHelper.CreateUser(_context_api, "user admin");
        DefaultHelper.CreateUser(_context_api, "user responsable", "Responsable");
        DefaultHelper.CreateUser(_context_api, "user user", "Utilisateur");

        // Action
        var response = await _client.GetAsync("/admin/users");

        // Tests
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadFromJsonAsync<AdminUsersResponseDto>();
        Assert.NotNull(content);

        var users = content.Users;
        var roles = content.Roles;
        Assert.NotNull(roles);
        Assert.NotEmpty(roles);

        Assert.IsType<List<UserAdminDtoExtand>>(users);
        Assert.Equal(3, users.Count);
    }

    [Fact]
    public async Task TestGetUsersAdminNullIfOnlyOneUser()
    {
        // Initialisation

        // Action
        var response = await _client.GetAsync("/admin/users");

        // Tests
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadFromJsonAsync<AdminUsersResponseDto>();
        Assert.NotNull(content);

        var users = content.Users;
        Assert.Null(users);
    }

    [Fact]
    public async Task TestUpdateUsersAdmin()
    {
        // Initialisation
        var user = DefaultHelper.CreateUser(_context_api);

        var payload = new[]
        {
            new UserAdminDto
            {
                UserId = user.UserId,
                UserRoleName = "Responsable"
            }
        };

        // Action
        var response = await _client.PutAsJsonAsync("/admin/users", payload);

        // Tests
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var updatedUser = _context_api.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .First(u => u.UserId == user.UserId);

        Assert.Equal("Responsable", updatedUser.Role!.RoleName);
    }

    [Fact]
    public async Task TestReadRoomsAdmin()
    {
        // Initialisation
        Room room_open = DefaultHelper.CreateRoom(_context_api);
        Room room_close = DefaultHelper.CreateRoom(_context_api, "close room", false);

        // Action
        var response = await _client.GetAsync("/room?admin=true");

        // Tests
        var rooms = await response.Content.ReadFromJsonAsync<List<RoomDto>>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(rooms);
        Assert.IsType<List<RoomDto>>(rooms);
        Assert.Equal(2, rooms.Count);
    }

    [Fact]
    public async Task TestReadRoomByIdAdmin()
    {
        Room room = DefaultHelper.CreateRoom(_context_api, "close room", false);

        var response = await _client.GetAsync($"/room/{room.RoomId}?admin=true");

        var roomDto = await response.Content.ReadFromJsonAsync<RoomDto>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(roomDto);
        Assert.IsType<RoomDto>(roomDto);
        Assert.Equal(room.RoomName, roomDto!.RoomName);
    }

    [Fact]
    public async Task TestUpdateUsersAdminHisRole()
    {
        // Initialisation
        var payload = new[]
        {
            new UserAdminDto
            {
                UserId = _user.UserId,
                UserRoleName = "Responsable"
            }
        };

        // Action
        var response = await _client.PutAsJsonAsync("/admin/users", payload);

        // Tests
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var notUpdatedUser = _context_api.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .First(u => u.UserId == _user.UserId);

        Assert.Equal("Administrateur", notUpdatedUser.Role!.RoleName);
    }

    [Fact]
    public async Task TestUpdateUsersAdminNotExist()
    {
        // Initialisation
        var payload = new[]
        {
            new UserAdminDto
            {
                UserId = 99999999,
                UserRoleName = "Responsable"
            }
        };

        // Action
        var response = await _client.PutAsJsonAsync("/admin/users", payload);

        // Tests
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }


}