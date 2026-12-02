using Moq;
using Xunit;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using BookHotelApi.Services;
using BookHotelApi.Repository.Interface;
using BookHotelApi.Models;
using Microsoft.Extensions.Logging.Abstractions;

namespace BookHotel.UnitTests;

public class RoomService_DeleteRoomTests
{
    [Fact]
    public void DeleteRoom_Should_Call_DeleteRoom_Once()
    {
        // ARRANGE
        var repoMock = new Mock<IRoomRepo>();
        var cacheMock = new Mock<IMemoryCache>();

        var room = new Room { RoomId = 1 };

        repoMock.Setup(r => r.GetRoomById(1)).Returns(room);

        var service = new RoomService(repoMock.Object, cacheMock.Object, NullLogger<RoomService>.Instance);

        // ACT
        service.DeleteRoom(1);

        // ASSERT
        repoMock.Verify(r => r.DeleteRoom(room), Times.Once);
    }

    [Fact]
    public void DeleteRoom_Should_Throw_When_Not_Found()
    {
        // ARRANGE
        var repoMock = new Mock<IRoomRepo>();
        var cacheMock = new Mock<IMemoryCache>();

        repoMock.Setup(r => r.GetRoomById(It.IsAny<int>()))
                .Returns((Room?)null);

        var service = new RoomService(repoMock.Object, cacheMock.Object, NullLogger<RoomService>.Instance);

        // ACT & ASSERT
        var ex = Assert.Throws<InvalidOperationException>(() =>
            service.DeleteRoom(1));

        Assert.NotNull(ex.InnerException);
        Assert.IsType<KeyNotFoundException>(ex.InnerException);
    }
}