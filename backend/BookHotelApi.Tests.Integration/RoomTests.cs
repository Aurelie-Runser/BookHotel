using Microsoft.EntityFrameworkCore;
using BookHotelApi.Data;
using BookHotelApi.DTOs;
using System.Net.Http.Json;
using System.Net;
using System.Text.Json;
using BookHotel.IntegrationTests.Helpers;
using BookHotelApi.Models;

namespace BookHotel.IntegrationTests;

public class RoomTests : IAsyncLifetime
{
    private TestDbFixture _fixture = new();
    private HttpClient _client = null!;
    private BookHotelApiContext _context_api = null!;

    public async Task InitializeAsync()
    {
        await _fixture.InitializeAsync();
        _context_api = _fixture.Context;
        _client = TestClientHelper.CreateTestClient(_fixture.Context);
    }

    public async Task DisposeAsync()
    {
        await _fixture.DisposeAsync();
        _client.Dispose();
    }

    [Fact]
    public async Task TestReadRooms()
    {
        Room room = DefaultHelper.CreateRoom(_context_api);
        Room room_close = DefaultHelper.CreateRoom(_context_api, "open room", false);

        var response = await _client.GetAsync("/room");

        var rooms = await response.Content.ReadFromJsonAsync<List<RoomDto>>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(rooms);
        Assert.IsType<List<RoomDto>>(rooms);
        Assert.Equal(1, rooms.Count);
        Assert.Equal(room.RoomName, rooms[0].RoomName);
    }

    [Fact]
    public async Task TestReadRoomById()
    {
        Room room = DefaultHelper.CreateRoom(_context_api);

        var response = await _client.GetAsync($"/room/{room.RoomId}");

        var roomDto = await response.Content.ReadFromJsonAsync<RoomDto>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(roomDto);
        Assert.IsType<RoomDto>(roomDto);
        Assert.Equal(room.RoomName, roomDto!.RoomName);
    }

    public static IEnumerable<object[]> RoomCreate =>
    new List<object[]>
    {
        new object[]
        {
            new RoomCreateDto
            {
                RoomName = "Room Add",
                RoomDescription = "Description",
                RoomPrice = 7,
                RoomCapacity = 3,
                RoomStar = 5,
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomCreateDto
            {
                RoomName = "Room  \u0001    Add",
                RoomDescription = "   Description   ",
                RoomPrice = 7,
                RoomCapacity = 3,
                RoomStar = 5,
                RoomIsOpen = true
            }
        },
    };
    [Theory]
    [MemberData(nameof(RoomCreate))]
    public async Task TestAddRoom(RoomCreateDto newRoom)
    {

        var response = await _client.PostAsJsonAsync("/room", newRoom);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        var document = JsonDocument.Parse(json);
        var roomCreatedId = document.RootElement.GetProperty("room_id").GetInt32();

        var roomCreated = await _context_api.Rooms.AsNoTracking()
            .FirstOrDefaultAsync(r => r.RoomId == roomCreatedId);

        Assert.NotNull(roomCreated);
        Assert.Equal("Room Add", roomCreated.RoomName);
        Assert.Equal("Description", roomCreated.RoomDescription);
        Assert.Equal(newRoom.RoomPrice, roomCreated.RoomPrice);
        Assert.Equal(newRoom.RoomCapacity, roomCreated.RoomCapacity);
        Assert.Equal(newRoom.RoomStar, roomCreated.RoomStar);
        Assert.Equal(newRoom.RoomIsOpen, roomCreated.RoomIsOpen);
    }

    [Fact]
    public async Task TestUpdateRoom()
    {
        Room room = DefaultHelper.CreateRoom(_context_api);

        var roomUpdate = new RoomUpdateDto
        {
            RoomId = room.RoomId,
            RoomName = room.RoomName + " Updated",
            RoomDescription = room.RoomDescription + " Updated",
            RoomPrice = room.RoomPrice + 1,
            RoomCapacity = room.RoomCapacity + 1,
            RoomStar = room.RoomStar + 1,
            RoomIsOpen = !room.RoomIsOpen
        };

        var response = await _client.PutAsJsonAsync($"/room/{room.RoomId}", roomUpdate);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var roomUpdated = await _context_api.Rooms.AsNoTracking()
            .FirstOrDefaultAsync(r => r.RoomId == room.RoomId);

        Assert.NotNull(roomUpdated);
        Assert.Equal(roomUpdate.RoomName, roomUpdated.RoomName);
        Assert.Equal(roomUpdate.RoomDescription, roomUpdated.RoomDescription);
        Assert.Equal(roomUpdate.RoomPrice, roomUpdated.RoomPrice);
        Assert.Equal(roomUpdate.RoomCapacity, roomUpdated.RoomCapacity);
        Assert.Equal(roomUpdate.RoomStar, roomUpdated.RoomStar);
        Assert.Equal(roomUpdate.RoomIsOpen, roomUpdated.RoomIsOpen);
    }

    [Fact]
    public async Task TestDeleteRoom()
    {
        Room room = DefaultHelper.CreateRoom(_context_api);

        var response = await _client.DeleteAsync($"/room/{room.RoomId}");
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var roomsEmpty = await _context_api.Rooms.AsNoTracking().ToListAsync();
        Assert.Empty(roomsEmpty);
    }
}