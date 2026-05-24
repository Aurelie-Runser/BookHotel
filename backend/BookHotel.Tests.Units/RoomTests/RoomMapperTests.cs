using System.ComponentModel.DataAnnotations;
using Xunit;
using BookHotelApi.DTOs;
using BookHotelApi.Models;

namespace BookHotel.UnitTests;

public class RoomMapperTests
{
    // =========================
    // 1. MAPPER TEST - CREATE ENTITY
    // =========================

    [Fact]
    public void ToRoomEntity_Should_Map_All_Properties()
    {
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

        var room = RoomMapper.ToRoomEntity(dto);

        Assert.Equal(dto.RoomName, room.RoomName);
        Assert.Equal(dto.RoomDescription, room.RoomDescription);
        Assert.Null(room.RoomPicture);
        Assert.Equal(dto.RoomPrice, room.RoomPrice);
        Assert.Equal(dto.RoomCapacity, room.RoomCapacity);
        Assert.Equal(dto.RoomStar, room.RoomStar);
        Assert.Equal(dto.RoomIsOpen, room.RoomIsOpen);
    }

    // =========================
    // 2. MAPPER TEST - DTO ROOMDTO
    // =========================

    [Fact]
    public void ToRoomDto_Should_Map_All_Properties_And_Convert_Image()
    {
        var room = new Room
        {
            RoomId = 1,
            RoomName = "Suite Deluxe",
            RoomDescription = "Grande chambre",
            RoomPrice = 120,
            RoomCapacity = 3,
            RoomStar = 4,
            RoomIsOpen = true,
            RoomPicture = new byte[] { 1, 2, 3 }
        };

        var dto = RoomMapper.ToRoomDto(room);

        Assert.Equal(room.RoomId, dto.RoomId);
        Assert.Equal(room.RoomName, dto.RoomName);
        Assert.Equal(room.RoomDescription, dto.RoomDescription);
        Assert.Equal(room.RoomPrice, dto.RoomPrice);
        Assert.Equal(room.RoomCapacity, dto.RoomCapacity);
        Assert.Equal(room.RoomStar, dto.RoomStar);
        Assert.Equal(room.RoomIsOpen, dto.RoomIsOpen);

        Assert.NotNull(dto.RoomPictureUrl);
        Assert.Equal(Convert.ToBase64String(room.RoomPicture!), dto.RoomPictureUrl);
    }

    [Fact]
    public void ToRoomDto_Should_Return_Null_Image_When_No_Picture()
    {
        var room = new Room
        {
            RoomId = 1,
            RoomName = "Suite",
            RoomDescription = "Desc",
            RoomPrice = 100,
            RoomCapacity = 2,
            RoomStar = 3,
            RoomIsOpen = true,
            RoomPicture = null
        };

        var dto = RoomMapper.ToRoomDto(room);

        Assert.Null(dto.RoomPictureUrl);
    }

    // =========================
    // 3. MAPPER TEST - RECEIVE DTO
    // =========================

    [Fact]
    public void ToRoomReceiveDto_Should_Map_All_Properties()
    {
        var room = new Room
        {
            RoomId = 10,
            RoomName = "Suite Deluxe",
            RoomDescription = "Grande chambre",
            RoomPrice = 120,
            RoomCapacity = 2,
            RoomStar = 4,
            RoomIsOpen = true,
            RoomPicture = new byte[] { 9, 9 }
        };

        var dto = RoomMapper.ToRoomReceiveDto(room);

        Assert.Equal(room.RoomId, dto.RoomId);
        Assert.Equal(room.RoomName, dto.RoomName);
        Assert.Equal(room.RoomDescription, dto.RoomDescription);
        Assert.Equal(room.RoomPrice, dto.RoomPrice);
        Assert.Equal(room.RoomCapacity, dto.RoomCapacity);
        Assert.Equal(room.RoomStar, dto.RoomStar);
        Assert.Equal(room.RoomIsOpen, dto.RoomIsOpen);

        Assert.Equal(Convert.ToBase64String(room.RoomPicture!), dto.RoomPictureUrl);
    }

    // =========================
    // 4. MAPPER TEST - UPDATE ENTITY
    // =========================

    [Fact]
    public void UpdateRoomEntity_Should_Update_All_Fields()
    {
        var room = new Room
        {
            RoomId = 1,
            RoomName = "Old",
            RoomDescription = "Old desc",
            RoomPrice = 10,
            RoomCapacity = 1,
            RoomStar = 1,
            RoomIsOpen = false
        };

        var dto = new RoomUpdateDto
        {
            RoomId = 1,
            RoomName = "New",
            RoomDescription = "New desc",
            RoomPrice = 200,
            RoomCapacity = 5,
            RoomStar = 5,
            RoomIsOpen = true,
            RoomPicture = new byte[] { 1, 1, 1 }
        };

        RoomMapper.UpdateRoomEntity(room, dto);

        Assert.Equal(dto.RoomName, room.RoomName);
        Assert.Equal(dto.RoomDescription, room.RoomDescription);
        Assert.Equal(dto.RoomPrice, room.RoomPrice);
        Assert.Equal(dto.RoomCapacity, room.RoomCapacity);
        Assert.Equal(dto.RoomStar, room.RoomStar);
        Assert.Equal(dto.RoomIsOpen, room.RoomIsOpen);
        Assert.Equal(dto.RoomPicture, room.RoomPicture);
    }

    // =========================
    // VALIDATION HELPERS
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
    // VALIDATION TESTS (EXISTANTS)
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