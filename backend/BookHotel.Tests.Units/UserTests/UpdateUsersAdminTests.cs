using Moq;
using Xunit;
using Microsoft.Extensions.Logging;
using BookHotelApi.Services;
using BookHotelApi.Repository.Interface;
using BookHotelApi.DTOs;
using BookHotelApi.Models;
using Microsoft.Extensions.Logging.Abstractions;

namespace BookHotel.UnitTests;

public class UserService_UpdateUsersAdminTests
{
    [Fact]
    public void UpdateUsersAdmin_Should_Update_Roles()
    {
        // ARRANGE
        var repoMock = new Mock<IUserRepo>();
        var roleRepoMock = new Mock<IRoleRepo>();

        var user = new User
        {
            UserId = 2,
            UserRoleId = 1,
            Role = new Role
            {
                RoleName = "Utilisateur"
            }
        };

        repoMock.Setup(r => r.GetUserById(2))
            .Returns(user);

        roleRepoMock.Setup(r => r.GetRoleIdByName("Admin"))
            .Returns(2);

        var service = new UserService(NullLogger<UserService>.Instance, repoMock.Object, roleRepoMock.Object);

        var users = new[]
        {
            new UserAdminDto
            {
                UserId = 2,
                UserRoleName = "Admin"
            }
        };

        // ACT
        service.UpdateUsersAdmin(users, 1);

        // ASSERT
        Assert.Equal(2, user.UserRoleId);

        repoMock.Verify(r => r.UpdateUser(), Times.Once);
    }

    [Fact]
    public void UpdateUsersAdmin_Should_Throw_When_User_Updates_Himself()
    {
        // ARRANGE
        var repoMock = new Mock<IUserRepo>();
        var roleRepoMock = new Mock<IRoleRepo>();

        var service = new UserService(NullLogger<UserService>.Instance, repoMock.Object, roleRepoMock.Object);

        var users = new[]
        {
            new UserAdminDto
            {
                UserId = 1,
                UserRoleName = "Admin"
            }
        };

        // ACT
        var ex = Assert.Throws<InvalidOperationException>(() =>
            service.UpdateUsersAdmin(users, 1));

        // ASSERT
        Assert.NotNull(ex.InnerException);
    }
}