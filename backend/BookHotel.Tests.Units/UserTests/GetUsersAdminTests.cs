using Moq;
using Xunit;
using Microsoft.Extensions.Logging;
using BookHotelApi.Services;
using BookHotelApi.Repository.Interface;
using BookHotelApi.Models;
using Microsoft.Extensions.Logging.Abstractions;

namespace BookHotel.UnitTests;

public class UserService_GetUsersAdminTests
{
    [Fact]
    public void GetUsersAdmin_Should_Return_Users()
    {
        // ARRANGE
        var repoMock = new Mock<IUserRepo>();
        var roleRepoMock = new Mock<IRoleRepo>();

        var users = new List<User>
        {
            new()
            {
                UserId = 1,
                Role = new Role { RoleName = "Admin" }
            },
            new()
            {
                UserId = 2,
                Role = new Role { RoleName = "Utilisateur" }
            }
        };

        repoMock.Setup(r => r.GetUsers())
            .Returns(users);

        var service = new UserService(NullLogger<UserService>.Instance, repoMock.Object, roleRepoMock.Object);

        // ACT
        var result = service.GetUsersAdmin(1);

        // ASSERT
        Assert.NotNull(result);
        Assert.Single(result!);
    }

    [Fact]
    public void GetUsersAdmin_Should_Return_Null_When_Empty()
    {
        // ARRANGE
        var repoMock = new Mock<IUserRepo>();
        var roleRepoMock = new Mock<IRoleRepo>();

        repoMock.Setup(r => r.GetUsers())
            .Returns(new List<User>());

        var service = new UserService(NullLogger<UserService>.Instance, repoMock.Object, roleRepoMock.Object);

        // ACT
        var result = service.GetUsersAdmin(1);

        // ASSERT
        Assert.Null(result);
    }

    [Fact]
    public void GetUsersAdmin_Should_Return_Null_When_Only_ConnectedUser()
    {
        // ARRANGE
        var repoMock = new Mock<IUserRepo>();
        var roleRepoMock = new Mock<IRoleRepo>();

        var connectedUserId = 1;

        repoMock.Setup(r => r.GetUsers())
            .Returns(new List<User>
            {
            new User { UserId = 1 }
            });

        var service = new UserService(NullLogger<UserService>.Instance, repoMock.Object, roleRepoMock.Object);

        // ACT
        var result = service.GetUsersAdmin(connectedUserId);

        // ASSERT
        Assert.Null(result);
    }
}