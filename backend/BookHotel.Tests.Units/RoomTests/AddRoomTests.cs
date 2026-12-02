using System;
using System.ComponentModel.DataAnnotations;
using Moq;
using Xunit;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using BookHotelApi.Models;
using BookHotelApi.DTOs;
using BookHotelApi.Repository.Interface;
using BookHotelApi.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace BookHotel.UnitTests;

public class RoomService_AddRoomTests
{
    // =========================
    // 1. SUCCESS CASE
    // =========================

    [Fact]
    public void AddRoom_Should_Return_Id_When_Room_Is_Valid()
    {
        // Arrange
        var cacheMock = new Mock<IMemoryCache>();

        var repoMock = new Mock<IRoomRepo>();

        repoMock
            .Setup(r => r.IsSameNameExists(It.IsAny<string>(), It.IsAny<int?>()))
            .Returns(false);

        repoMock
            .Setup(r => r.AddRoom(It.IsAny<Room>()))
            .Returns(10);

        var service = new RoomService(repoMock.Object, cacheMock.Object, NullLogger<RoomService>.Instance);

        var dto = new RoomCreateDto
        {
            RoomName = "Suite Deluxe",
            RoomDescription = "Grande chambre",
            RoomPrice = 120,
            RoomCapacity = 2,
            RoomStar = 4,
            RoomIsOpen = true
        };

        // Act
        var result = service.AddRoom(dto);

        // Assert
        Assert.Equal(10, result);
    }

    // =========================
    // 2. DUPLICATE NAME
    // =========================

    [Fact]
    public void AddRoom_Should_Throw_InvalidOperationException_When_Name_Already_Exists()
    {
        // Arrange
        var cacheMock = new Mock<IMemoryCache>();
        var repoMock = new Mock<IRoomRepo>();

        repoMock
            .Setup(r => r.IsSameNameExists(It.IsAny<string>(), It.IsAny<int?>()))
            .Returns(true);

        var service = new RoomService(repoMock.Object, cacheMock.Object, NullLogger<RoomService>.Instance);

        var dto = new RoomCreateDto
        {
            RoomName = "Suite Deluxe",
            RoomDescription = "desc",
            RoomPrice = 100,
            RoomCapacity = 2,
            RoomStar = 4,
            RoomIsOpen = true
        };

        // Act
        var ex = Assert.Throws<InvalidOperationException>(() =>
            service.AddRoom(dto));

        // Assert
        Assert.NotNull(ex.InnerException);
        Assert.IsType<ValidationException>(ex.InnerException);
        Assert.Equal("Une chambre avec ce nom existe déjà.", ex.InnerException.Message);
    }

    // =========================
    // 3. VERIFY REPO CALLED
    // =========================

    [Fact]
    public void AddRoom_Should_Call_AddRoom_Once()
    {
        // Arrange
        var repoMock = new Mock<IRoomRepo>();
        var cacheMock = new Mock<IMemoryCache>();

        repoMock
            .Setup(r => r.IsSameNameExists(It.IsAny<string>(), It.IsAny<int?>()))
            .Returns(false);

        repoMock
            .Setup(r => r.AddRoom(It.IsAny<Room>()))
            .Returns(1);

        var service = new RoomService(repoMock.Object, cacheMock.Object, NullLogger<RoomService>.Instance);

        var dto = new RoomCreateDto
        {
            RoomName = "Suite Deluxe",
            RoomDescription = "desc",
            RoomPrice = 100,
            RoomCapacity = 2,
            RoomStar = 4,
            RoomIsOpen = true
        };

        // Act
        service.AddRoom(dto);

        // Assert
        repoMock.Verify(r => r.AddRoom(It.IsAny<Room>()), Times.Once);
    }
    // =========================
    // 4. EXCEPTION WRAPPING TEST
    // =========================

    [Fact]
    public void AddRoom_Should_Throw_InvalidOperationException_When_Repository_Fails()
    {
        // Arrange
        var repoMock = new Mock<IRoomRepo>();
        var cacheMock = new Mock<IMemoryCache>();

        repoMock
            .Setup(r => r.IsSameNameExists(It.IsAny<string>(), It.IsAny<int?>()))
            .Returns(false);

        repoMock
            .Setup(r => r.AddRoom(It.IsAny<Room>()))
            .Throws(new Exception("DB error"));

        var service = new RoomService(repoMock.Object, cacheMock.Object, NullLogger<RoomService>.Instance);

        var dto = new RoomCreateDto
        {
            RoomName = "Suite Deluxe",
            RoomDescription = "desc",
            RoomPrice = 100,
            RoomCapacity = 2,
            RoomStar = 4,
            RoomIsOpen = true
        };

        // Act
        var ex = Assert.Throws<InvalidOperationException>(() =>
            service.AddRoom(dto));

        // Assert
        Assert.Equal("Une erreur a été rencontrée lors de la création de la chambre.", ex.Message);
        Assert.NotNull(ex.InnerException);
        Assert.Equal("DB error", ex.InnerException.Message);
    }

}