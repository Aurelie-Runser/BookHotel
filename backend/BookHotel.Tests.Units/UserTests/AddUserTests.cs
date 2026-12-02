using Moq;
using Xunit;
using Microsoft.Extensions.Logging;
using BookHotelApi.Services;
using BookHotelApi.Repository.Interface;
using BookHotelApi.DTOs;
using BookHotelApi.Models;
using BookHotelApi.Utils;
using Microsoft.Extensions.Logging.Abstractions;

namespace BookHotel.UnitTests;

public class UserService_AddUserTests
{
    [Fact]
    public void AddUser_Should_Create_User()
    {
        // ARRANGE
        var repoMock = new Mock<IUserRepo>();
        var roleRepoMock = new Mock<IRoleRepo>();

        var dto = new UserCreateDto
        {
            UserLastname = "Dupont",
            UserFirstname = "Jean",
            UserEmail = "jean@test.com",
            UserPassword = "password123!"
        };

        var createdUser = new User
        {
            UserId = 1,
            UserEmail = dto.UserEmail,
            Role = new Role
            {
                RoleName = Roles.Utilisateur
            }
        };

        repoMock.Setup(r => r.GetUserByEmail(dto.UserEmail))
            .Returns((User?)null);

        roleRepoMock.Setup(r => r.GetRoleIdByName(Roles.Utilisateur))
            .Returns(1);

        repoMock.Setup(r => r.AddUser(It.IsAny<User>()))
            .Returns(createdUser);

        repoMock.Setup(r => r.GetUserById(1))
            .Returns(createdUser);

        var service = new UserService(NullLogger<UserService>.Instance, repoMock.Object, roleRepoMock.Object);

        // ACT
        var result = service.AddUser(dto);

        // ASSERT
        Assert.NotNull(result);
        Assert.Equal(dto.UserEmail, result!.UserEmail);
    }

    [Fact]
    public void AddUser_Should_Throw_When_Email_Already_Exists()
    {
        // ARRANGE
        var repoMock = new Mock<IUserRepo>();
        var roleRepoMock = new Mock<IRoleRepo>();

        var dto = new UserCreateDto
        {
            UserEmail = "test@test.com"
        };

        repoMock.Setup(r => r.GetUserByEmail(dto.UserEmail))
            .Returns(new User());

        var service = new UserService(NullLogger<UserService>.Instance, repoMock.Object, roleRepoMock.Object);

        // ACT
        var ex = Assert.Throws<InvalidOperationException>(() =>
            service.AddUser(dto));

        // ASSERT
        Assert.NotNull(ex.InnerException);
    }
}