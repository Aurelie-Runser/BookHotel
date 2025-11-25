using Microsoft.EntityFrameworkCore;
using BookHotelApi.Data;
using BookHotelApi.Services;
using BookHotelApi.Repository;
using BookHotelApi.Models;
using BookHotelApi.DTOs;

namespace IntegrationTests;

public class UserIntegrationTestsError : IClassFixture<DatabaseFixture>, IDisposable
{
    private readonly BookHotelApiContext _context_api;
    private readonly UserService _userService;

    public UserIntegrationTestsError(DatabaseFixture fixture)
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

    // ------------------------------------------------------------
    //  POST : AddUser — FAIL (email déjà utilisé)
    // ------------------------------------------------------------
    [Fact]
    public async Task TestAddUserFail_EmailAlreadyExists()
    {
        // Initialisation
        var user1 = new User
        {
            UserLastname = "Lastname",
            UserFirstname = "Firstname",
            UserEmail = "user@example.com",
            UserPassword = "password"
        };
        _context_api.Users.Add(user1);
        await _context_api.SaveChangesAsync();

        var newUser = new UserCreateDto
        {
            UserLastname = "New",
            UserFirstname = "User",
            UserEmail = "user@example.com", // même email
            UserPassword = "password"
        };

        // Action + Tests
        var ex = Assert.Throws<InvalidOperationException>(() => _userService.AddUser(newUser));
        Assert.Equal("Une erreur a été rencontrée lors de la création de votre compte.", ex.Message);
    }

    // ------------------------------------------------------------
    //  PUT : UpdateUser — FAIL (user introuvable)
    // ------------------------------------------------------------
    [Fact]
    public void TestUpdateUserFail_UserNotFound()
    {
        // Initialisation
        var userUpdate = new UserUpdateDto
        {
            UserLastname = "New Lastname",
            UserFirstname = "New Firstname",
            UserEmail = "new@example.com",
            UserPassword = "password"
        };

        // Action + Tests
        var ex = Assert.Throws<InvalidOperationException>(() => _userService.UpdateUser(999, userUpdate));
        Assert.Equal("Une erreur a été rencontrée lors de la modification de votre compte.", ex.Message);
    }

    // ------------------------------------------------------------
    //  DELETE : DeleteUser — FAIL (user introuvable)
    // ------------------------------------------------------------
    [Fact]
    public void TestDeleteUserFail_UserNotFound()
    {
        // Initialisation → aucun user créé

        // Action + Tests
        var ex = Assert.Throws<KeyNotFoundException>(() => _userService.DeleteUser(999));
        Assert.Equal("Votre compte n'a pas été trouvé. Rien n'a été supprimé.", ex.Message);
    }

    // ------------------------------------------------------------
    //  DELETE : DeleteUser — FAIL (erreur interne)
    // ------------------------------------------------------------
    [Fact]
    public async Task TestDeleteUserFail_InternalError()
    {
        // Initialisation
        var user1 = new User
        {
            UserLastname = "Lastname",
            UserFirstname = "Firstname",
            UserEmail = "user@example.com",
            UserPassword = "password"
        };
        _context_api.Users.Add(user1);
        await _context_api.SaveChangesAsync();

        var user = _context_api.Users.First();

        // On force une erreur interne :
        // → On supprime manuellement la row et on appelle DeleteUser() encore une fois
        _context_api.Users.Remove(user);
        await _context_api.SaveChangesAsync();

        // Action + Tests
        var ex = Assert.Throws<KeyNotFoundException>(() => _userService.DeleteUser(user.UserId));
        Assert.Equal("Votre compte n'a pas été trouvé. Rien n'a été supprimé.", ex.Message);
    }
}
