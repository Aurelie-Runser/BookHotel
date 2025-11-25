using Microsoft.EntityFrameworkCore;
using BookHotelApi.Data;
using BookHotelApi.Services;
using BookHotelApi.Repository;
using BookHotelApi.Models;
using BookHotelApi.DTOs;
using Org.BouncyCastle.Bcpg;

namespace IntegrationTests;

public class UserIntegrationTests : IClassFixture<DatabaseFixture>, IDisposable
{
    private readonly BookHotelApiContext _context_api;
    private readonly UserService _userService;

    public UserIntegrationTests(DatabaseFixture fixture)
    {

        var options = new DbContextOptionsBuilder<BookHotelApiContext>()
            .UseNpgsql(fixture._connectionString)
            .Options;

        _context_api = new BookHotelApiContext(options);

        _userService = new UserService(new UserRepo(_context_api), new RoleRepo(_context_api));
    }

    public void Dispose()
    {
        _context_api.Users.RemoveRange(_context_api.Users.ToList());
        _context_api.SaveChanges();
    }

    [Fact]
    public void TestGetProfil()
    {
        // Initialisation
        var value_UserLastname = "Lastname";
        var value_UserFirstname = "Firstname";
        var value_UserEmail = "user@example.com";
        var value_UserPassword = "password";

        var user1 = new User
        {
            UserLastname = value_UserLastname,
            UserFirstname = value_UserFirstname,
            UserEmail = value_UserEmail,
            UserPassword = value_UserPassword
        };
        _context_api.Users.Add(user1);
        _context_api.SaveChanges();
        var users = _context_api.Users.ToList();

        // Action
        var user = _userService.GetUserById(users[0].UserId);

        // Tests
        Assert.NotNull(user);
        Assert.Equal(value_UserLastname, user.UserLastname);
        Assert.Equal(value_UserFirstname, user.UserFirstname);
        Assert.Equal(value_UserEmail, user.UserEmail);
        var passwordProp = typeof(UserDto).GetProperty("UserPassword");
        Assert.Null(passwordProp);
    }

    [Fact]
    public async Task TestAddUser()
    {
        // Initialisation
        var value_UserLastname = "Lastname";
        var value_UserFirstname = "Firstname";
        var value_UserEmail = "user@example.com";
        var value_UserPassword = "password";

        // Action
        var newUser = new UserCreateDto
        {
            UserLastname = value_UserLastname,
            UserFirstname = value_UserFirstname,
            UserEmail = value_UserEmail,
            UserPassword = value_UserPassword
        };

        var userAdded = _userService.AddUser(newUser);

        // Tests
        var userCreated = await _context_api.Users.FirstOrDefaultAsync(r => r.UserId == userAdded.UserId);
        Assert.NotNull(userCreated);
        Assert.Equal(value_UserLastname, userCreated.UserLastname);
        Assert.Equal(value_UserFirstname, userCreated.UserFirstname);
        Assert.Equal(value_UserEmail, userCreated.UserEmail);
        Assert.True(
                BCrypt.Net.BCrypt.Verify(value_UserPassword, userCreated.UserPassword),
                "Le mot de passe n'a pas été correctement hashé ou ajouté"
            );
    }

    [Fact]
    public async void TestUpdateUser()
    {
        // Initialisation
        var value_UserLastname = "Lastname";
        var value_UserFirstname = "Firstname";
        var value_UserEmail = "user@example.com";
        var value_UserPassword = "password";

        var value_2_UserLastname = "Lastname 2";
        var value_2_UserFirstname = "Firstname 2";
        var value_2_UserEmail = "user2@example.com";
        var value_2_UserPassword = "password2";

        var user1 = new User
        {
            UserLastname = value_UserLastname,
            UserFirstname = value_UserFirstname,
            UserEmail = value_UserEmail,
            UserPassword = BCrypt.Net.BCrypt.HashPassword(value_UserPassword)
        };
        _context_api.Users.Add(user1);
        await _context_api.SaveChangesAsync();

        var user = _context_api.Users.ToList()[0];

        // Action
        var userUpdate = new UserUpdateDto
        {
            UserLastname = value_2_UserLastname,
            UserFirstname = value_2_UserFirstname,
            UserEmail = value_2_UserEmail,
            UserPassword = value_2_UserPassword
        };

       _userService.UpdateUser(user.UserId, userUpdate);
        await _context_api.SaveChangesAsync();

        // Tests
        var userUpdated = _context_api.Users.FirstOrDefault(r => r.UserId == user.UserId);
        Assert.NotNull(userUpdated);
        Assert.Equal(user.UserId, userUpdated.UserId);
        Assert.Equal(value_2_UserLastname, userUpdated.UserLastname);
        Assert.Equal(value_2_UserFirstname, userUpdated.UserFirstname);
        Assert.Equal(value_2_UserEmail, userUpdated.UserEmail);
        Assert.True(
                BCrypt.Net.BCrypt.Verify(value_2_UserPassword, userUpdated.UserPassword),
                "Le mot de passe n'a pas été correctement hashé ou mis à jour"
            );
    }

    [Fact]
    public async Task TestDeleteUser()
    {
        // Initialisation
        var value_UserLastname = "Lastname";
        var value_UserFirstname = "Firstname";
        var value_UserEmail = "user@example.com";
        var value_UserPassword = "password";

        var user1 = new User
        {
            UserLastname = value_UserLastname,
            UserFirstname = value_UserFirstname,
            UserEmail = value_UserEmail,
            UserPassword = value_UserPassword
        };
        _context_api.Users.Add(user1);
        await _context_api.SaveChangesAsync();
        var users = _context_api.Users.ToList();

        // Action
        _userService.DeleteUser(users[0].UserId);
        var usersEmpty = await _context_api.Users.ToListAsync();

        // Tests
        Assert.Empty(usersEmpty);
    }

}