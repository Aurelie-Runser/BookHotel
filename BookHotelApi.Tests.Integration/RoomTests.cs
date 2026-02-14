using Microsoft.EntityFrameworkCore;
using BookHotelApi.Data;
using BookHotelApi.Services;
using BookHotelApi.Repository;
using BookHotelApi.Models;
using BookHotelApi.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using System.Net;
using System.Text.Json;
using System.Text;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;

namespace BookHotel.IntegrationTests;

public class RoomTests : IClassFixture<DatabaseFixture>, IDisposable
{
    private readonly BookHotelApiContext _context_api;
    private readonly HttpClient _client;

    public RoomTests(DatabaseFixture fixture)
    {
        var options = new DbContextOptionsBuilder<BookHotelApiContext>()
            .UseNpgsql(fixture._connectionString)
            .Options;

        _context_api = new BookHotelApiContext(options);

        _client = fixture._client;

        // Fake du token
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Test");
    }

    public void Dispose()
    {
        _context_api.Rooms.RemoveRange(_context_api.Rooms.ToList());
        _context_api.SaveChanges();
    }

    // ============================================================
    //  HELPERS DE CRÉATION D'ENTITÉS
    // ============================================================

    private Room CreateRoom(string name = "Room Default")
    {
        var room = new Room
        {
            RoomName = name,
            RoomDescription = "Description",
            RoomPrice = 50,
            RoomCapacity = 2,
            RoomStar = 3,
            RoomIsOpen = true
        };

        _context_api.Rooms.Add(room);
        _context_api.SaveChanges();

        return room;
    }

    // ============================================================
    //  FIN HELPERS
    // ============================================================

    [Fact]
    public async void TestReadRoomsNull()
    {
        // Initialisation

        // Action
        var response = await _client.GetAsync("/room");

        // Tests
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async void TestReadRooms()
    {
        // Initialisation
        CreateRoom("Room Read");

        // Action
        var response = await _client.GetAsync("/room");

        // Tests
        var rooms = await response.Content.ReadFromJsonAsync<List<RoomDto>>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.IsType<List<RoomDto>>(rooms);
        Assert.NotNull(rooms);
        Assert.Equal("Room Read", rooms[0].RoomName);
    }

    [Fact]
    public async void TestReadRoomById()
    {
        // Initialisation
        Room room = CreateRoom("Room Read By Id");

        // Action
        var response = await _client.GetAsync($"/room/{room.RoomId}");

        // Tests
        var roomDto = await response.Content.ReadFromJsonAsync<RoomDto>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(roomDto);
        Assert.IsType<RoomDto>(roomDto);
        Assert.Equal("Room Read By Id", roomDto!.RoomName);
    }

    [Fact]
    public async Task TestAddRoom()
    {
        // Initialisation
        var value_roomName = "Room Add";
        var value_roomDescription = "Description";
        var value_roomPrice = 7;
        var value_roomCapacity = 3;
        var value_roomStar = 5;
        var value_roomIsOpen = true;

        RoomCreateDto newRoom = new RoomCreateDto
        {
            RoomName = value_roomName,
            RoomDescription = value_roomDescription,
            RoomPrice = value_roomPrice,
            RoomCapacity = value_roomCapacity,
            RoomStar = value_roomStar,
            RoomIsOpen = value_roomIsOpen
        };

        // Action
        var response = await _client.PostAsJsonAsync("/room", newRoom);

        // Tests
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            // récupération de la room créé directement depuis la bdd
        var json = await response.Content.ReadAsStringAsync();
        var document = JsonDocument.Parse(json);
        var roomCreatedId = document.RootElement
            .GetProperty("room_id")
            .GetInt32();
        var roomCreated = await _context_api.Rooms.AsNoTracking().FirstOrDefaultAsync(r => r.RoomId == roomCreatedId);

        Assert.NotNull(roomCreated);
        Assert.Equal(value_roomName, roomCreated.RoomName);
        Assert.Equal(value_roomDescription, roomCreated.RoomDescription);
        Assert.Equal(value_roomPrice, roomCreated.RoomPrice);
        Assert.Equal(value_roomCapacity, roomCreated.RoomCapacity);
        Assert.Equal(value_roomStar, roomCreated.RoomStar);
        Assert.Equal(value_roomIsOpen, roomCreated.RoomIsOpen);
    }


    [Fact]
    public async Task TestUpdateRoom()
    {
        // Initialisation
        Room room = CreateRoom("Room Update");

        var value_roomName = room.RoomName + " Updated";
        var value_roomDescription = room.RoomDescription + " Updated";
        var value_roomPrice = room.RoomPrice + 1;
        var value_roomCapacity = room.RoomCapacity + 1;
        var value_roomStar = room.RoomStar + 1;
        var value_roomIsOpen = !room.RoomIsOpen;

        RoomUpdateDto roomUpdate = new RoomUpdateDto
        {
            RoomId = room.RoomId,
            RoomName = value_roomName,
            RoomDescription = value_roomDescription,
            RoomPrice = value_roomPrice,
            RoomCapacity = value_roomCapacity,
            RoomStar = value_roomStar,
            RoomIsOpen = value_roomIsOpen
        };

        // Action
        var response = await _client.PutAsJsonAsync($"/room/{room.RoomId}", roomUpdate);

        // Tests
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var roomUpdated = await _context_api.Rooms.AsNoTracking().FirstOrDefaultAsync(r => r.RoomId == room.RoomId);
        Assert.NotNull(roomUpdated);
        Assert.Equal(value_roomName, roomUpdated.RoomName);
        Assert.Equal(value_roomDescription, roomUpdated.RoomDescription);
        Assert.Equal(value_roomPrice, roomUpdated.RoomPrice);
        Assert.Equal(value_roomCapacity, roomUpdated.RoomCapacity);
        Assert.Equal(value_roomStar, roomUpdated.RoomStar);
        Assert.Equal(value_roomIsOpen, roomUpdated.RoomIsOpen);
    }
    
    [Fact]
    public async Task TestDeleteRoom()
    {
        // Initialisation
        Room room = CreateRoom("Room Delete");

        // Action
        var response = await _client.DeleteAsync($"/room/{room.RoomId}");

        // Tests
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var roomsEmpty = await _context_api.Rooms.AsNoTracking().ToListAsync();
        Assert.Empty(roomsEmpty);
    }
    
}
