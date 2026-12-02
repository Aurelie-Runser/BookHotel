using Moq;
using Xunit;
using Microsoft.Extensions.Logging;
using BookHotelApi.Services;
using BookHotelApi.Repository.Interface;
using BookHotelApi.Models;
using Microsoft.Extensions.Logging.Abstractions;

namespace BookHotel.UnitTests;

public class UserService_DeleteUserTests
{
    [Fact]
    public void DeleteUser_Should_Call_Delete()
    {
        // ARRANGE
        var repoMock = new Mock<IUserRepo>();
        var roleRepoMock = new Mock<IRoleRepo>();

        var user = new User
        {
            UserId = 1
        };

        repoMock.Setup(r => r.GetUserById(1))
            .Returns(user);

        var service = new UserService(NullLogger<UserService>.Instance, repoMock.Object, roleRepoMock.Object);

        // ACT
        service.DeleteUser(1);

        // ASSERT
        repoMock.Verify(r => r.DeleteUser(user), Times.Once);
    }

    [Fact]
    public void DeleteUser_Should_Throw_When_User_Not_Found()
    {
        // ARRANGE
        var repoMock = new Mock<IUserRepo>();
        var roleRepoMock = new Mock<IRoleRepo>();

        repoMock.Setup(r => r.GetUserById(It.IsAny<int>()))
            .Returns((User?)null);

        var service = new UserService(NullLogger<UserService>.Instance, repoMock.Object, roleRepoMock.Object);

        // ACT
        var ex = Assert.Throws<KeyNotFoundException>(() =>
            service.DeleteUser(1));

        // ASSERT
        Assert.Equal("Votre compte est introuvable.", ex.Message);
    }
    
}