using Microsoft.EntityFrameworkCore;
using BookHotelApi.Data;
using BookHotelApi.Services;
using BookHotelApi.Repository;
using BookHotelApi.Models;
using BookHotelApi.DTOs;

namespace IntegrationTests;

public class RoomIntegrationTests : IClassFixture<DatabaseFixture>, IDisposable
{
    private readonly BookHotelApiContext _context_api;
    private readonly RoomService _roomService;

    public RoomIntegrationTests(DatabaseFixture fixture)
    {

        var options = new DbContextOptionsBuilder<BookHotelApiContext>()
            .UseNpgsql(fixture._connectionString)
            .Options;

        _context_api = new BookHotelApiContext(options);

        _roomService = new RoomService(new RoomRepo(_context_api));
    }

    public void Dispose()
    {
        _context_api.Rooms.RemoveRange(_context_api.Rooms.ToList());
        _context_api.SaveChanges();
    }

    [Fact]
    public void TestReadRooms()
    {
        // Initialisation
        var value_roomName = "Room Name 1";
        var value_roomDescription = "Description";
        var value_roomPrice = 7;
        var value_roomCapacity = 3;
        var value_roomStar = 5;
        var value_roomIsOpen = true;

        var room1 = new Room
        {
            RoomName = value_roomName,
            RoomDescription = value_roomDescription,
            RoomPicture = null,
            RoomPrice = value_roomPrice,
            RoomCapacity = value_roomCapacity,
            RoomStar = value_roomStar,
            RoomIsOpen = value_roomIsOpen
        };
        _context_api.Rooms.Add(room1);
        _context_api.SaveChanges();

        // Action
        var rooms = _roomService.GetRooms();

        // Tests
        Assert.NotNull(rooms);
    }

    [Fact]
    public void TestReadOneRoom()
    {
        // Initialisation
        var room1 = new Room
        {
            RoomName = "ReadRoom 1",
            RoomDescription = "Description room 1",
            RoomPicture = null,
            RoomPrice = 100,
            RoomCapacity = 2,
            RoomStar = 4,
            RoomIsOpen = true
        };
        var room2 = new Room
        {
            RoomName = "ReadRoom 2",
            RoomDescription = "Description room 2",
            RoomPicture = null,
            RoomPrice = 150,
            RoomCapacity = 4,
            RoomStar = 5,
            RoomIsOpen = true
        };
        _context_api.Rooms.AddRange(room1, room2);
        _context_api.SaveChanges();
        var rooms = _context_api.Rooms.ToList();

        // Action
        var room = _roomService.GetRoomById(rooms[0].RoomId);

        // Tests
        Assert.NotNull(room);
        Assert.Equal("ReadRoom 1", room.RoomName);
        Assert.Equal("Description room 1", room.RoomDescription);
        Assert.Equal(100, room.RoomPrice);
        Assert.Equal(2, room.RoomCapacity);
        Assert.Equal(4, room.RoomStar);
        Assert.True(room.RoomIsOpen);
    }

    [Fact]
    public async Task TestAddRoom()
    {
        // Initialisation
        var value_roomName = "Room Name 1";
        var value_roomDescription = "Description";
        var value_roomPrice = 7;
        var value_roomCapacity = 3;
        var value_roomStar = 5;
        var value_roomIsOpen = true;
        // Action
        var newRoom = new RoomCreateDto
        {
            RoomName = value_roomName,
            RoomDescription = value_roomDescription,
            RoomPrice = value_roomPrice,
            RoomCapacity = value_roomCapacity,
            RoomStar = value_roomStar,
            RoomIsOpen = value_roomIsOpen
        };

        _roomService.AddRoom(newRoom);

        // Tests
        var roomCreated = await _context_api.Rooms.FirstOrDefaultAsync(r => r.RoomId == 1);
        Assert.NotNull(roomCreated);
        Assert.True(roomCreated.RoomId > 0);
        Assert.Equal(value_roomName, roomCreated.RoomName);
        Assert.Equal(value_roomDescription, roomCreated.RoomDescription);
        Assert.Equal(value_roomPrice, roomCreated.RoomPrice);
        Assert.Equal(value_roomCapacity, roomCreated.RoomCapacity);
        Assert.Equal(value_roomStar, roomCreated.RoomStar);
        Assert.Equal(value_roomIsOpen, roomCreated.RoomIsOpen);
    }

    [Fact]
    public void TestUpdateRoom()
    {
        // Initialisation
        var room = new Room
        {
            RoomName = "UpdateRoom 1",
            RoomDescription = "Description initiale",
            RoomPicture = null,
            RoomPrice = 100,
            RoomCapacity = 2,
            RoomStar = 3,
            RoomIsOpen = true
        };

        _context_api.Rooms.Add(room);
        _context_api.SaveChanges();
        var rooms = _context_api.Rooms.ToList();

        // Action
        var roomUpdate = new RoomUpdateDto
        {
            RoomName = "UpdateRoom 2",
            RoomDescription = "Description modifiée",
            RoomPicture = null,
            RoomPrice = 150,
            RoomCapacity = 4,
            RoomStar = 5,
            RoomIsOpen = false
        };

        _roomService.UpdateRoom(rooms[0].RoomId, roomUpdate);

        // Tests
        var roomUpdated = _context_api.Rooms.FirstOrDefault(r => r.RoomId == rooms[0].RoomId);
        Assert.NotNull(roomUpdated);
        Assert.Equal(rooms[0].RoomId, roomUpdated.RoomId);
        Assert.Equal("UpdateRoom 2", roomUpdated.RoomName);
        Assert.Equal("Description modifiée", roomUpdated.RoomDescription);
        Assert.Equal(150, roomUpdated.RoomPrice);
        Assert.Equal(4, roomUpdated.RoomCapacity);
        Assert.Equal(5, roomUpdated.RoomStar);
        Assert.False(roomUpdated.RoomIsOpen);
    }

    [Fact]
    public async Task TestDeleteRoom()
    {
        // Initialisation
        var room = new Room
        {
            RoomName = "DeleteRoom",
            RoomDescription = "Room à supprimer",
            RoomPicture = null,
            RoomPrice = 100,
            RoomCapacity = 2,
            RoomStar = 3,
            RoomIsOpen = true
        };

        _context_api.Rooms.Add(room);
        await _context_api.SaveChangesAsync();
        var rooms = _context_api.Rooms.ToList();

        // Action
        _roomService.DeleteRoom(rooms[0].RoomId);
        var roomsEmpty = await _context_api.Rooms.ToListAsync();

        // Tests
        Assert.Empty(roomsEmpty);
    }

}