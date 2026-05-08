using Microsoft.EntityFrameworkCore;
using BookHotelApi.Data;
using BookHotelApi.DTOs;
using System.Net.Http.Json;
using System.Net;
using System.Text.Json;
using BookHotel.IntegrationTests.Helpers;
using BookHotelApi.Models;

namespace BookHotel.IntegrationTests;

public class RoomTestsError : IAsyncLifetime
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
    public async void TestReadRoomsNull()
    {
        // Initialisation

        // Action
        var response = await _client.GetAsync("/room");

        // Tests
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async void TestReadRoomsNullIfAllCloses()
    {
        // Initialisation
        Room room = DefaultHelper.CreateRoom(_context_api, "close room", false);

        // Action
        var response = await _client.GetAsync("/room");

        // Tests
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async void TestReadRoomByIdNotExist()
    {
        // Initialisation  

        // Action
        var response = await _client.GetAsync("/room/999");

        // Tests
        var roomDto = await response.Content.ReadFromJsonAsync<RoomDto>();

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotNull(roomDto);
    }

    [Fact]
    public async void TestAddRoomWithSameName()
    {
        // Initialisation
        string room_name = "Room With Same Name";
        
        Room room1 = DefaultHelper.CreateRoom(_context_api, room_name);

        // Action
        RoomCreateDto newRoom = new RoomCreateDto
        {
            RoomName = room_name, // même nom
            RoomDescription = "Description 2",
            RoomPrice = 150,
            RoomCapacity = 3,
            RoomStar = 4,
            RoomIsOpen = true
        };

        var response = await _client.PostAsJsonAsync("/room", newRoom);

        // Tests
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var rooms = _context_api.Rooms.AsNoTracking().ToList();
        Assert.Single(rooms);
    }

    public static IEnumerable<object[]> InvalidRoomsCreate =>
    new List<object[]>
    {
        new object[]
        {
            new RoomCreateDto
            {
                RoomName = "AB", // nom trop court (min 3)
                RoomDescription = "Description valide",
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomCreateDto
            {
                RoomName = "Nom qui est beaucoup beaucoup trop long pour validation de 50 caractères maximum", // nom trop long (max 50)
                RoomDescription = "Description valide",
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomCreateDto
            {
                RoomName = "", // nom vide
                RoomDescription = "Description valide",
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomCreateDto
            {
                RoomName = "Nom valide",
                RoomDescription = "Desc", // description trop courte (min 5)
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomCreateDto
            {
                RoomName = "Nom valide",
                RoomDescription = "Desciption !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!",
                    // description trop longue (max 100)
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomCreateDto
            {
                RoomName = "Nom valide",
                RoomDescription = "", // description vide
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomCreateDto
            {
                RoomName = "Nom valide",
                RoomDescription = "Description valide",
                RoomPrice = 0, // prix invalide
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomCreateDto
            {
                RoomName = "Nom valide",
                RoomDescription = "Description valide",
                RoomPrice = -10, // prix négatif
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomCreateDto
            {
                RoomName = "Nom valide",
                RoomDescription = "Description valide",
                RoomPrice = 100,
                RoomCapacity = 0, // capacité invalide (min 1)
                RoomStar = 3,
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomCreateDto
            {
                RoomName = "Nom valide",
                RoomDescription = "Description valide",
                RoomPrice = 100,
                RoomCapacity = 25, // capacité trop grande (max 20)
                RoomStar = 3,
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomCreateDto
            {
                RoomName = "Nom valide",
                RoomDescription = "Description valide",
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 0, // étoiles invalides (min 1)
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomCreateDto
            {
                RoomName = "Nom valide",
                RoomDescription = "Description valide",
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 6, // étoiles invalides (max 5)
                RoomIsOpen = true
            }
        },
    };
    [Theory]
    [MemberData(nameof(InvalidRoomsCreate))]
    public async Task TestAddRoomBadFormat(RoomCreateDto invalidRoom)
    {
        // Action
        var response = await _client.PostAsJsonAsync("/room", invalidRoom);

        // Tests
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var rooms = _context_api.Rooms.AsNoTracking().ToList();
        Assert.Empty(rooms);
    }
    
    [Fact]
    public async void TestUpdateRoomNotExist()
    {
        // Initialisation
        RoomUpdateDto roomUpdate = new RoomUpdateDto
        {
            RoomId = 999,
            RoomName = "Room inexistante",
            RoomDescription = "Description",
            RoomPrice = 100,
            RoomCapacity = 2,
            RoomStar = 3,
            RoomIsOpen = true
        };

        // Action
        var response = await _client.PutAsJsonAsync("/room/999", roomUpdate);

        // Tests
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var rooms = _context_api.Rooms.AsNoTracking().ToList();
        Assert.Empty(rooms);
    }

    public static IEnumerable<object[]> InvalidRoomsUpdate =>
    new List<object[]>
    {
        new object[]
        {
            new RoomUpdateDto
            {
                RoomId = 1,
                RoomName = "AB", // nom trop court (min 3)
                RoomDescription = "Description",
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomUpdateDto
            {
                RoomId = 1,
                RoomName = "", // nom vide
                RoomDescription = "Description",
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomUpdateDto
            {
                RoomId = 1,
                RoomName = "Room Default",
                RoomDescription = "Desc", // description trop courte (min 5)
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomUpdateDto
            {
                RoomId = 1,
                RoomName = "Room Default",
                RoomDescription = "", // description vide
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomUpdateDto
            {
                RoomId = 1,
                RoomName = "Room Default",
                RoomDescription = "Description",
                RoomPrice = 0, // prix invalide
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomUpdateDto
            {
                RoomId = 1,
                RoomName = "Room Default",
                RoomDescription = "Description",
                RoomPrice = -50, // prix négatif
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomUpdateDto
            {
                RoomId = 1,
                RoomName = "Room Default",
                RoomDescription = "Description",
                RoomPrice = 100,
                RoomCapacity = 0, // capacité invalide
                RoomStar = 3,
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomUpdateDto
            {
                RoomId = 1,
                RoomName = "Room Default",
                RoomDescription = "Description",
                RoomPrice = 100,
                RoomCapacity = 25, // capacité trop grande (max 20)
                RoomStar = 3,
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomUpdateDto
            {
                RoomId = 1,
                RoomName = "Room Default",
                RoomDescription = "Description",
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 0, // étoiles invalides (min 1)
                RoomIsOpen = true
            }
        },
        new object[]
        {
            new RoomUpdateDto
            {
                RoomId = 1,
                RoomName = "Room Default",
                RoomDescription = "Description",
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 6, // étoiles invalides (max 5)
                RoomIsOpen = true
            }
        },
    };

    [Theory]
    [MemberData(nameof(InvalidRoomsUpdate))]
    public async void TestUpdateRoomBadFormat(RoomUpdateDto invalidRoom)
    {
        // Initialisation
        var room1 = DefaultHelper.CreateRoom(_context_api);

        // Action
        var response = await _client.PutAsJsonAsync("/room/1", invalidRoom);

        // Tests
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var roomNotUpdated = _context_api.Rooms.AsNoTracking().FirstOrDefault(r => r.RoomId == room1.RoomId);
        
        Assert.NotNull(roomNotUpdated);
        Assert.Equal("Room Default", roomNotUpdated.RoomName);
        Assert.Equal("Description", roomNotUpdated.RoomDescription);
        Assert.Equal(100, roomNotUpdated.RoomPrice);
        Assert.Equal(2, roomNotUpdated.RoomCapacity);
        Assert.Equal(3, roomNotUpdated.RoomStar);
        Assert.True(roomNotUpdated.RoomIsOpen);
    }


    [Fact]
    public async void TestDeleteRoomNotExist()
    {
        // Initialisation
        DefaultHelper.CreateRoom(_context_api);

        // Action
        var response = await _client.DeleteAsync($"/room/999");

        // Tests
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var roomsSingle = await _context_api.Rooms.AsNoTracking().ToListAsync();
        Assert.Single(roomsSingle);
    }

}
