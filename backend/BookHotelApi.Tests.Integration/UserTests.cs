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

public class UserTests : IAsyncLifetime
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
    public async void TestGetProfil()
    {
        // Action
        var response = await _client.GetAsync("/user/profil");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var user = await response.Content.ReadFromJsonAsync<UserDto>();
        Assert.IsType<UserDto>(user);
        Assert.NotNull(user);
        Assert.Equal(_user.UserLastname, user.UserLastname);
        Assert.Equal(_user.UserFirstname, user.UserFirstname);
        Assert.Equal(_user.UserEmail, user.UserEmail);
    }

    [Fact]
    public async Task TestLoginUser()
    {
        // Initialisation
        var userLogin = new UserLoginDto
        {
            Email = _user.UserEmail,
            Password = "testpassword1!"
        };

        // Action
        var response = await _client.PostAsJsonAsync("/user/login", userLogin);

        // Test
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var roleReturn = json.GetProperty("role").GetString();

        Assert.Equal(_user.Role!.RoleName, roleReturn);
    }

    [Fact]
    public async Task TestAddUser()
    {
        // Initialisation
        UserCreateDto userNew = new UserCreateDto
        {
            UserLastname = "UserCreatedLastname",
            UserFirstname = "UserCreatedFirstname",
            UserEmail = "user@add.com",
            UserPassword = "password123!"
        };

        // Action
        var response = await _client.PostAsJsonAsync("/user", userNew);

        // Test
        // Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        
        var location = response.Headers.Location!.ToString();
        var userId = int.Parse(location.Split('/').Last());

        var userCreated = await _context_api.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == userId);
        Assert.NotNull(userCreated);
        Assert.Equal(userNew.UserLastname, userCreated.UserLastname);
        Assert.Equal(userNew.UserFirstname, userCreated.UserFirstname);
        Assert.Equal(userNew.UserEmail, userCreated.UserEmail);
        Assert.True(
            BCrypt.Net.BCrypt.Verify(userNew.UserPassword, userCreated.UserPassword),
            "Le mot de passe n'a pas été correctement hashé ou ajouté"
        );
    }

    public static IEnumerable<object[]> ValidUsersUpdate =>
    new List<object[]>
    {
        new object[]
        {
            new UserUpdateDto
            {
                UserLastname = "LastnameUpdate",
                UserFirstname = "FirstnameUpdate",
                UserEmail = "user@newmail.fr",
                UserPassword = "password Upadated 1!"
            }
        },
        new object[]
        {
            new UserUpdateDto
            {
                UserLastname = "LastnameUpdate",
                UserFirstname = "FirstnameUpdate",
                UserEmail = "user@test.fr",
                UserPassword = null
            }
        },
    };
    [Theory]
    [MemberData(nameof(ValidUsersUpdate))]
    public async void TestUpdateUser(UserUpdateDto userUpdate)
    {
        // Action
        var response = await _client.PutAsJsonAsync($"/user", userUpdate);

        // Tests
        // Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var userUpdated = _context_api.Users.AsNoTracking().FirstOrDefault(r => r.UserId == _user.UserId);
        Assert.NotNull(userUpdated);
        Assert.Equal(userUpdate.UserLastname, userUpdated.UserLastname);
        Assert.Equal(userUpdate.UserFirstname, userUpdated.UserFirstname);
        Assert.Equal(userUpdate.UserEmail, userUpdated.UserEmail);

        if(!userUpdate.UserPassword.IsNullOrEmpty())
        {
            Assert.True(
                    BCrypt.Net.BCrypt.Verify(userUpdate.UserPassword, userUpdated.UserPassword),
                    "Le mot de passe n'a pas été correctement hashé ou mis à jour."
                );
        }
        else
        {
            Assert.NotNull(userUpdated.UserPassword);
            Assert.Equal(_user.UserPassword, userUpdated.UserPassword);
        }
    }

    [Fact]
    public async Task TestDeleteUser()
    {
        // Action
        var response = await _client.DeleteAsync($"/user");

        // Tests
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var usersEmpty = await _context_api.Users.AsNoTracking().ToListAsync();
        Assert.Empty(usersEmpty);
    }

}