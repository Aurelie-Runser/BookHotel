// using Microsoft.EntityFrameworkCore;
// using BookHotelApi.Data;
// using BookHotelApi.Services;
// using BookHotelApi.Repository;
// using BookHotelApi.Models;
// using BookHotelApi.DTOs;

// namespace IntegrationTests;

// public class RoomIntegrationTests : IClassFixture<DatabaseFixture>, IDisposable
// {
//     private readonly BookHotelApiContext _context_api;
//     private readonly RoomService _roomService;

//     public RoomIntegrationTests(DatabaseFixture fixture)
//     {

//         var options = new DbContextOptionsBuilder<BookHotelApiContext>()
//             .UseNpgsql(fixture._connectionString)
//             .Options;

//         _context_api = new BookHotelApiContext(options);

//         _roomService = new RoomService(new RoomRepo(_context_api));
//     }

//     public void Dispose()
//     {
//         _context_api.Rooms.RemoveRange(_context_api.Rooms.ToList());
//         _context_api.SaveChanges();
//     }

//     [Fact]
//     public void TestReadRooms()
//     {
//         // Initialisation
//         var value_roomName = "Room Name 1";
//         var value_roomDescription = "Description";
//         var value_roomPrice = 7;
//         var value_roomCapacity = 3;
//         var value_roomStar = 5;
//         var value_roomIsOpen = true;

//         var room1 = new Room
//         {
//             RoomName = value_roomName,
//             RoomDescription = value_roomDescription,
//             RoomPicture = null,
//             RoomPrice = value_roomPrice,
//             RoomCapacity = value_roomCapacity,
//             RoomStar = value_roomStar,
//             RoomIsOpen = value_roomIsOpen
//         };
//         _context_api.Rooms.Add(room1);
//         _context_api.SaveChanges();

//         // Action
//         var rooms = _roomService.GetRooms();

//         // Tests
//         Assert.NotNull(rooms);
//     }

//     // [Fact]
//     // public void TestReadOneRoom()
//     // {
//     //     // Initialisation
//     //     var room1 = new Room
//     //     {
//     //         Name = "ReadRoom 1",
//     //         Adress = "adresse",
//     //         Capacity = 10,
//     //         Area = 20,
//     //         Groupe = "Petite Réunion",
//     //     };
//     //     var room2 = new Room
//     //     {
//     //         Name = "ReadRoom 2",
//     //         Adress = "adresse 2",
//     //         Capacity = 15,
//     //         Area = 25,
//     //         Groupe = "Gala",
//     //     };
//     //     _context_api.Rooms.AddRange(room1, room2);
//     //     _context_api.SaveChanges();
//     //     var rooms = _context_api.Rooms.ToList();

//     //     // Action
//     //     var room = _roomService.GetRoomById(rooms[0].Id);

//     //     // Tests
//     //     Assert.NotNull(room);
//     //     Assert.Equal("ReadRoom 1", room.Name);
//     //     Assert.Equal("adresse", room.Adress);
//     //     Assert.Equal(10, room.Capacity);
//     //     Assert.Equal(20, room.Area);
//     //     Assert.Equal("Petite Réunion", room.Groupe);
//     // }

//     [Fact]
//     public async Task TestAddRoom()
//     {
//         // Initialisation
//         var value_roomName = "Room Name 1";
//         var value_roomDescription = "Description";
//         var value_roomPrice = 7;
//         var value_roomCapacity = 3;
//         var value_roomStar = 5;
//         var value_roomIsOpen = true;
//         // Action
//         var newRoom = new RoomCreateDto
//         {
//             RoomName = value_roomName,
//             RoomDescription = value_roomDescription,
//             RoomPrice = value_roomPrice,
//             RoomCapacity = value_roomCapacity,
//             RoomStar = value_roomStar,
//             RoomIsOpen = value_roomIsOpen
//         };

//         _roomService.AddRoom(newRoom);

//         // Tests
//         var roomCreated = await _context_api.Rooms.FirstOrDefaultAsync(r => r.RoomId == 1);
//         Assert.NotNull(roomCreated);
//         Assert.True(roomCreated.RoomId > 0);
//         Assert.Equal(value_roomName, roomCreated.RoomName);
//         Assert.Equal(value_roomDescription, roomCreated.RoomDescription);
//         Assert.Equal(value_roomPrice, roomCreated.RoomPrice);
//         Assert.Equal(value_roomCapacity, roomCreated.RoomCapacity);
//         Assert.Equal(value_roomStar, roomCreated.RoomStar);
//         Assert.Equal(value_roomIsOpen, roomCreated.RoomIsOpen);
//     }

//     // [Fact]
//     // public void TestUpdateRoom()
//     // {
//     //     // Initialisation
//     //     var room = new Room
//     //     {
//     //         Name = "UpdateRoom 1",
//     //         Adress = "adresse",
//     //         Capacity = 10,
//     //         Area = 20,
//     //         Groupe = "Petite Réunion",
//     //     };

//     //     _context_api.Rooms.Add(room);
//     //     _context_api.SaveChanges();
//     //     var rooms = _context_api.Rooms.ToList();

//     //     // Action
//     //     var roomUpdate = new Room
//     //     {
//     //         Id = rooms[0].Id,
//     //         Name = "UpdateRoom 2",
//     //         Adress = "adresse 2",
//     //         Capacity = 15,
//     //         Area = 20,
//     //         Groupe = "Moyenne Réunion",
//     //         IsAccessible = true,
//     //     };

//     //     _roomService.UpdateRoom(roomUpdate, null);

//     //     // Tests
//     //     var roomUpdated = _context_api.Rooms.FirstOrDefault(r => r.Id == rooms[0].Id);
//     //     Assert.NotNull(roomUpdated);
//     //     Assert.Equal(rooms[0].Id, roomUpdated.Id);
//     //     Assert.Equal("UpdateRoom 2", roomUpdated.Name);
//     //     Assert.Equal("adresse 2", roomUpdated.Adress);
//     //     Assert.Equal("Moyenne Réunion", roomUpdated.Groupe);
//     //     Assert.Equal(15, roomUpdated.Capacity);
//     //     Assert.Equal(20, roomUpdated.Area);
//     //     Assert.True(roomUpdated.IsAccessible);
//     // }

//     // [Fact]
//     // public async Task TestDeleteRoom()
//     // {
//     //     // Initialisation
//     //     var room = new Room
//     //     {
//     //         Name = "DeleteRoom",
//     //         Adress = "adresse",
//     //         Capacity = 10,
//     //         Area = 20,
//     //         Groupe = "Petite Réunion",
//     //     };

//     //     _context_api.Rooms.Add(room);
//     //     await _context_api.SaveChangesAsync();
//     //     var rooms = _context_api.Rooms.ToList();

//     //     // Action
//     //     _roomService.DeleteRoom(rooms[0].Id);
//     //     var roomsEmpty = await _context_api.Rooms.ToListAsync();

//     //     // Tests
//     //     Assert.Empty(roomsEmpty);
//     // }

// }