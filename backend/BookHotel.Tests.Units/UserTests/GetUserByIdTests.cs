using Moq;
using Xunit;
using Microsoft.Extensions.Logging;
using BookHotelApi.Services;
using BookHotelApi.Repository.Interface;
using BookHotelApi.Models;
using Microsoft.Extensions.Logging.Abstractions;

namespace BookHotel.UnitTests;

public class UserService_GetUserByIdTests
{
    [Fact]
    public void GetUserById_Should_Return_UserDto()
    {
        // ARRANGE
        var repoMock = new Mock<IUserRepo>();
        var roleRepoMock = new Mock<IRoleRepo>();

        var user = new User
        {
            UserId = 1,
            UserLastname = "Dupont",
            UserFirstname = "Jean",
            UserEmail = "jean@test.com"
        };

        repoMock.Setup(r => r.GetUserById(1))
            .Returns(user);

        var service = new UserService(NullLogger<UserService>.Instance, repoMock.Object, roleRepoMock.Object);

        // ACT
        var result = service.GetUserById(1);

        // ASSERT
        Assert.NotNull(result);
        Assert.Equal(user.UserLastname, result!.UserLastname);
    }

    [Fact]
    public void GetUserById_Should_Return_Null_When_Not_Found()
    {
        // ARRANGE
        var repoMock = new Mock<IUserRepo>();
        var roleRepoMock = new Mock<IRoleRepo>();

        repoMock.Setup(r => r.GetUserById(It.IsAny<int>()))
            .Returns((User?)null);

        var service = new UserService(NullLogger<UserService>.Instance, repoMock.Object, roleRepoMock.Object);

        // ACT
        var result = service.GetUserById(1);

        // ASSERT
        Assert.Null(result);
    }
}