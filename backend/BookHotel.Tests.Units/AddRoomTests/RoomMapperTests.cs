using System.ComponentModel.DataAnnotations;
using Xunit;
using BookHotelApi.DTOs;
using BookHotelApi.Models;

namespace BookHotel.UnitTests;

public class RoomTests
{
    // =========================
    // 1. MAPPER TEST
    // =========================

    [Fact]
    public void ToRoomEntity_Should_Map_All_Properties()
    {
        // Arrange
        var dto = new RoomCreateDto
        {
            RoomName = "Suite Deluxe",
            RoomDescription = "Grande chambre",
            RoomPicture = null,
            RoomPrice = 150,
            RoomCapacity = 4,
            RoomStar = 5,
            RoomIsOpen = true
        };

        // Act
        var room = RoomMapper.ToRoomEntity(dto);

        // Assert
        Assert.Equal(dto.RoomName, room.RoomName);
        Assert.Equal(dto.RoomDescription, room.RoomDescription);
        Assert.Null(room.RoomPicture);
        Assert.Equal(dto.RoomPrice, room.RoomPrice);
        Assert.Equal(dto.RoomCapacity, room.RoomCapacity);
        Assert.Equal(dto.RoomStar, room.RoomStar);
        Assert.Equal(dto.RoomIsOpen, room.RoomIsOpen);
    }

    // =========================
    // 2. VALIDATION HELPERS
    // =========================

    private IList<ValidationResult> Validate(Room room)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(room);

        Validator.TryValidateObject(room, context, results, true);

        return results;
    }

    private Room CreateValidRoom()
    {
        return new Room
        {
            RoomName = "Suite Deluxe",
            RoomDescription = "Grande chambre moderne",
            RoomPrice = 120,
            RoomCapacity = 4,
            RoomStar = 5,
            RoomIsOpen = true
        };
    }

    // =========================
    // 3. NAME VALIDATION
    // =========================

    [Fact]
    public void Room_Should_Be_Invalid_When_Name_Is_Too_Short()
    {
        var room = CreateValidRoom();
        room.RoomName = "AB";

        var result = Validate(room);

        Assert.Contains(result, r =>
            r.ErrorMessage == "Le nom doit contenir entre 3 et 50 charactères.");
    }

    [Fact]
    public void Room_Should_Be_Invalid_When_Name_Is_Null()
    {
        var room = CreateValidRoom();
        room.RoomName = null!;

        var result = Validate(room);

        Assert.NotEmpty(result);
    }

    // =========================
    // 4. DESCRIPTION VALIDATION
    // =========================

    [Fact]
    public void Room_Should_Be_Invalid_When_Description_Is_Too_Short()
    {
        var room = CreateValidRoom();
        room.RoomDescription = "1234";

        var result = Validate(room);

        Assert.Contains(result, r =>
            r.ErrorMessage == "La description doit contenir entre 5 et 100 charactères.");
    }

    [Fact]
    public void Room_Should_Be_Invalid_When_Description_Is_Null()
    {
        var room = CreateValidRoom();
        room.RoomDescription = null!;

        var result = Validate(room);

        Assert.NotEmpty(result);
    }

    // =========================
    // 5. PRICE VALIDATION
    // =========================

    [Fact]
    public void Room_Should_Be_Invalid_When_Price_Is_Negative()
    {
        var room = CreateValidRoom();
        room.RoomPrice = -10;

        var result = Validate(room);

        Assert.NotEmpty(result);
    }

    [Fact]
    public void Room_Should_Be_Invalid_When_Price_Is_Zero()
    {
        var room = CreateValidRoom();
        room.RoomPrice = 0;

        var result = Validate(room);

        Assert.NotEmpty(result);
    }

    // =========================
    // 6. CAPACITY VALIDATION
    // =========================

    [Fact]
    public void Room_Should_Be_Invalid_When_Capacity_Is_Too_Low()
    {
        var room = CreateValidRoom();
        room.RoomCapacity = 0;

        var result = Validate(room);

        Assert.NotEmpty(result);
    }

    [Fact]
    public void Room_Should_Be_Invalid_When_Capacity_Is_Too_High()
    {
        var room = CreateValidRoom();
        room.RoomCapacity = 25;

        var result = Validate(room);

        Assert.NotEmpty(result);
    }

    // =========================
    // 7. STAR VALIDATION
    // =========================

    [Fact]
    public void Room_Should_Be_Invalid_When_Star_Is_Too_Low()
    {
        var room = CreateValidRoom();
        room.RoomStar = 0;

        var result = Validate(room);

        Assert.Contains(result, r =>
            r.ErrorMessage == "Une chambre ne peut avoir une note qu'entre 1 et 5 compris.");
    }

    [Fact]
    public void Room_Should_Be_Invalid_When_Star_Is_Too_High()
    {
        var room = CreateValidRoom();
        room.RoomStar = 6;

        var result = Validate(room);

        Assert.Contains(result, r =>
            r.ErrorMessage == "Une chambre ne peut avoir une note qu'entre 1 et 5 compris.");
    }
}