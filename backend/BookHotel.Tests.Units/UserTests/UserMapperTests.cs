using System.ComponentModel.DataAnnotations;
using BookHotelApi.DTOs;
using BookHotelApi.Models;
using Xunit;

namespace BookHotel.UnitTests;

public class UserMapperTests
{
    // ARRANGE / ACT helper
    private List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(model);

        Validator.TryValidateObject(model, context, results, true);

        return results;
    }

    [Fact]
    public void ToUserDto_Should_Map_All_Fields()
    {
        // ARRANGE
        var user = new User
        {
            UserLastname = "Dupont",
            UserFirstname = "Jean",
            UserEmail = "jean@test.com"
        };

        // ACT
        var dto = UserMapper.ToUserDto(user);

        // ASSERT
        Assert.Equal(user.UserLastname, dto.UserLastname);
        Assert.Equal(user.UserFirstname, dto.UserFirstname);
        Assert.Equal(user.UserEmail, dto.UserEmail);
    }

    [Fact]
    public void ToUserAdminDto_Should_Map_All_Fields()
    {
        // ARRANGE
        var user = new User
        {
            UserId = 1,
            UserLastname = "Dupont",
            UserFirstname = "Jean",
            Role = new Role
            {
                RoleName = "Admin"
            }
        };

        // ACT
        var dto = UserMapper.ToUserAdminDto(user);

        // ASSERT
        Assert.Equal(user.UserId, dto.UserId);
        Assert.Equal(user.UserLastname, dto.UserLastname);
        Assert.Equal(user.UserFirstname, dto.UserFirstname);
        Assert.Equal("Admin", dto.UserRoleName);
    }

    [Fact]
    public void ToUserEntity_Should_Map_All_Fields()
    {
        // ARRANGE
        var dto = new UserCreateDto
        {
            UserLastname = "Martin",
            UserFirstname = "Paul",
            UserEmail = "paul@test.com",
            UserPassword = "password123"
        };

        // ACT
        var entity = UserMapper.ToUserEntity(dto);

        // ASSERT
        Assert.Equal(dto.UserLastname, entity.UserLastname);
        Assert.Equal(dto.UserFirstname, entity.UserFirstname);
        Assert.Equal(dto.UserEmail, entity.UserEmail);

        Assert.NotEqual(dto.UserPassword, entity.UserPassword);

        Assert.True(
            BCrypt.Net.BCrypt.Verify(dto.UserPassword, entity.UserPassword)
        );
    }

    [Fact]
    public void UserReceiveDto_Should_Be_Invalid_When_Lastname_Is_Too_Short()
    {
        // ARRANGE
        var dto = new UserReceiveDto
        {
            UserLastname = "A",
            UserFirstname = "Jean",
            UserEmail = "jean@test.com"
        };

        // ACT
        var results = Validate(dto);

        // ASSERT
        Assert.Contains(results, r =>
            r.ErrorMessage == "Le nom doit contenir entre 2 et 20 caractères.");
    }

    [Fact]
    public void UserReceiveDto_Should_Be_Invalid_When_Firstname_Is_Invalid()
    {
        // ARRANGE
        var dto = new UserReceiveDto
        {
            UserLastname = "Dupont",
            UserFirstname = "Jean123",
            UserEmail = "jean@test.com"
        };

        // ACT
        var results = Validate(dto);

        // ASSERT
        Assert.Contains(results, r =>
            r.ErrorMessage == "Le prénom ne peut contenir que des lettres, des espaces, des tirets et des apostrophes.");
    }

    [Fact]
    public void UserReceiveDto_Should_Be_Invalid_When_Email_Is_Invalid()
    {
        // ARRANGE
        var dto = new UserReceiveDto
        {
            UserLastname = "Dupont",
            UserFirstname = "Jean",
            UserEmail = "badmail"
        };

        // ACT
        var results = Validate(dto);

        // ASSERT
        Assert.Contains(results, r =>
            r.ErrorMessage == "L'email n'est pas au bon format.");
    }

    [Fact]
    public void UserCreateDto_Should_Be_Invalid_When_Password_Is_Too_Short()
    {
        // ARRANGE
        var dto = new UserCreateDto
        {
            UserLastname = "Dupont",
            UserFirstname = "Jean",
            UserEmail = "jean@test.com",
            UserPassword = "ab"
        };

        // ACT
        var results = Validate(dto);

        // ASSERT
        Assert.Contains(results, r =>
            r.ErrorMessage == "Le mot de passe doit contenir entre 12 et 254 caractères.");
    }

    [Fact]
    public void UserUpdateDto_Should_Be_Invalid_When_Password_Not_Contain_Number()
    {
        // ARRANGE
        var dto = new UserUpdateDto
        {
            UserLastname = "Dupont",
            UserFirstname = "Jean",
            UserEmail = "jean@test.com",
            UserPassword = "abcdefghijklmnopqrstuvwxyz!"
        };

        // ACT
        var results = Validate(dto);

        // ASSERT
        Assert.Contains(results, r =>
            r.ErrorMessage == "Le mot de passe doit contenir au moins une lettre, un chiffre et un caractère spécial.");
    }

    [Fact]
    public void UserUpdateDto_Should_Be_Invalid_When_Password_Not_Contain_Special_Character()
    {
        // ARRANGE
        var dto = new UserUpdateDto
        {
            UserLastname = "Dupont",
            UserFirstname = "Jean",
            UserEmail = "jean@test.com",
            UserPassword = "abcdefghijklmnopqrstuvwxyz1"
        };

        // ACT
        var results = Validate(dto);

        // ASSERT
        Assert.Contains(results, r =>
            r.ErrorMessage == "Le mot de passe doit contenir au moins une lettre, un chiffre et un caractère spécial.");
    }

    [Fact]
    public void UserUpdateDto_Should_Be_Invalid_When_Password_Not_Contain_Letter()
    {
        // ARRANGE
        var dto = new UserUpdateDto
        {
            UserLastname = "Dupont",
            UserFirstname = "Jean",
            UserEmail = "jean@test.com",
            UserPassword = "1234567890!?"
        };

        // ACT
        var results = Validate(dto);

        // ASSERT
        Assert.Contains(results, r =>
            r.ErrorMessage == "Le mot de passe doit contenir au moins une lettre, un chiffre et un caractère spécial.");
    }

    [Fact]
    public void UserReceiveDto_Should_Be_Valid()
    {
        // ARRANGE
        var dto = new UserReceiveDto
        {
            UserLastname = "Dupont",
            UserFirstname = "Jean",
            UserEmail = "jean@test.com"
        };

        // ACT
        var results = Validate(dto);

        // ASSERT
        Assert.Empty(results);
    }

    [Fact]
    public void UserCreateDto_Should_Be_Valid()
    {
        // ARRANGE
        var dto = new UserCreateDto
        {
            UserLastname = "Dupont",
            UserFirstname = "Jean",
            UserEmail = "jean@test.com",
            UserPassword = "password123!"
        };

        // ACT
        var results = Validate(dto);

        // ASSERT
        Assert.Empty(results);
    }
}