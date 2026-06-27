using Moq;
using Xunit;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using BookHotelApi.Services;
using BookHotelApi.Repository.Interface;
using BookHotelApi.Models;
using BookHotelApi.DTOs;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging.Abstractions;

namespace BookHotel.UnitTests;

public class RoomService_UpdateRoomTests
{
    [Fact]
    public void UpdateRoom_Should_Update_Successfully()
    {
        // ARRANGE
        var repoMock = new Mock<IRoomRepo>();
        var cacheMock = new Mock<IMemoryCache>();

        var room = new Room
        {
            RoomId = 1,
            RoomName = "Old",
            RoomDescription = "Old desc",
            RoomPrice = 100,
            RoomCapacity = 2,
            RoomStar = 3,
            RoomIsOpen = true
        };

        repoMock.Setup(r => r.GetRoomById(1)).Returns(room);
        repoMock.Setup(r => r.IsSameNameExists(It.IsAny<string>(), 1)).Returns(false);

        var service = new RoomService(repoMock.Object, cacheMock.Object, NullLogger<RoomService>.Instance);

        var dto = new RoomUpdateDto
        {
            RoomId = 1,
            RoomName = "New",
            RoomDescription = "New desc",
            RoomPrice = 200,
            RoomCapacity = 5,
            RoomStar = 5,
            RoomIsOpen = true
        };

        // ACT
        service.UpdateRoom(1, dto);

        // ASSERT
        repoMock.Verify(r => r.UpdateRoom(It.IsAny<Room>()), Times.Once);
    }

    [Fact]
    public void UpdateRoom_Should_Throw_When_Room_Not_Found()
    {
        // ARRANGE
        var repoMock = new Mock<IRoomRepo>();
        var cacheMock = new Mock<IMemoryCache>();

        repoMock.Setup(r => r.GetRoomById(It.IsAny<int>()))
                .Returns((Room?)null);

        var service = new RoomService(repoMock.Object, cacheMock.Object, NullLogger<RoomService>.Instance);

        var dto = new RoomUpdateDto
        {
            RoomId = 1,
            RoomName = "Test",
            RoomDescription = "Test",
            RoomPrice = 100,
            RoomCapacity = 2,
            RoomStar = 3,
            RoomIsOpen = true
        };

        // ACT & ASSERT
        var ex = Assert.Throws<InvalidOperationException>(() =>
            service.UpdateRoom(1, dto));

        Assert.NotNull(ex.InnerException);
        Assert.IsType<KeyNotFoundException>(ex.InnerException);
    }

    [Fact]
    public void UpdateRoom_Should_Throw_When_Name_Already_Exists()
    {
        // ARRANGE
        var repoMock = new Mock<IRoomRepo>();
        var cacheMock = new Mock<IMemoryCache>();

        var room = new Room { RoomId = 1 };

        repoMock.Setup(r => r.GetRoomById(1)).Returns(room);
        repoMock.Setup(r => r.IsSameNameExists(It.IsAny<string>(), 1)).Returns(true);

        var service = new RoomService(repoMock.Object, cacheMock.Object, NullLogger<RoomService>.Instance);

        var dto = new RoomUpdateDto
        {
            RoomId = 1,
            RoomName = "Duplicate",
            RoomDescription = "desc",
            RoomPrice = 100,
            RoomCapacity = 2,
            RoomStar = 3,
            RoomIsOpen = true
        };

        // ACT & ASSERT
        var ex = Assert.Throws<InvalidOperationException>(() =>
            service.UpdateRoom(1, dto));

        Assert.IsType<ValidationException>(ex.InnerException);
    }
}