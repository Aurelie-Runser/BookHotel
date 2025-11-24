// using Microsoft.EntityFrameworkCore;
// using BookHotelApi.Data;
// using BookHotelApi.Services;
// using BookHotelApi.Repository;

// namespace IntegrationTests;

// public class RoomIntegrationTestsError : IClassFixture<DatabaseFixture>, IDisposable
// {
//     private readonly BookHotelApiContext _context_api;
//     private readonly RoomService _roomService;

//     public RoomIntegrationTestsError(DatabaseFixture fixture)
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
//     public void TestReadOneRoomNotExist()
//     {
//         // Initialisation  

//         // Action
//         var room = _roomService.GetRoomById(1);

//         // Tests
//         Assert.Null(room);
//     }

//     public static IEnumerable<object[]> InvalidRooms =>
//     new List<object[]>
//     {
//         new object[]
//         {
//             new Room
//             {
//                 Name = "", // nom vide
//                 Adress = "123 rue A",
//                 Capacity = 10,
//                 Area = 30,
//                 Groupe = Groupes.AllowedGroupes[0],
//             },
//             "La salle n'est pas au bon format"
//         },
//         new object[]
//         {
//             new Room
//             {
//                 Name = "Salle Test",
//                 Adress = "", // adresse vide
//                 Capacity = 10,
//                 Area = 30,
//                 Groupe = Groupes.AllowedGroupes[0],
//             },
//             "La salle n'est pas au bon format"
//         },
//         new object[]
//         {
//             new Room
//             {
//                 Name = "Salle Test",
//                 Adress = "123 rue A",
//                 Capacity = 10,
//                 Area = 30,
//                 Groupe = "", // groupe vide
//             },
//             "La salle n'est pas au bon format"
//         },
//         new object[]
//         {
//             new Room
//             {
//                 Name = "Salle Test",
//                 Adress = "123 rue A",
//                 Capacity = 99999, // trop grande capacité
//                 Area = 30,
//                 Groupe = Groupes.AllowedGroupes[0],
//             },
//             "La salle n'est pas au bon format"
//         },
//         new object[]
//         {
//             new Room
//             {
//                 Name = "Salle Test",
//                 Adress = "123 rue A",
//                 Capacity = 10,
//                 Area = 300000, // trop grande superficie
//                 Groupe = Groupes.AllowedGroupes[0],
//             },
//             "La salle n'est pas au bon format"
//         },
//     };
//     [Theory]
//     [MemberData(nameof(InvalidRooms))]
//     public void TestAddRoomBadFormat(Room invalidRoom, string expectedMessage)
//     {
//         // Initialisation

//         // Action
//         var exception = Assert.Throws<ArgumentException>(() =>
//         {
//             _roomService.AddRoom(invalidRoom, null);
//         });

//         // Tests
//         Assert.Equal(expectedMessage, exception.Message);

//         var rooms = _context_api.Rooms.ToList();
//         Assert.Empty(rooms);
//     }

//     public static IEnumerable<object[]> InvalidRoomsUpdate =>
//     new List<object[]>
//     {
//         new object[]
//         {
//             new Room
//             {
//                 Name = "", // nom vide
//                 Adress = "123 rue A",
//                 Capacity = 10,
//                 Area = 30,
//                 Groupe = Groupes.AllowedGroupes[0],
//             },
//             "La salle n'est pas au bon format"
//         },
//         new object[]
//         {
//             new Room
//             {
//                 Name = "Salle Test",
//                 Adress = "", // adresse vide
//                 Capacity = 10,
//                 Area = 30,
//                 Groupe = Groupes.AllowedGroupes[0],
//             },
//             "La salle n'est pas au bon format"
//         },
//         new object[]
//         {
//             new Room
//             {
//                 Name = "Salle Test",
//                 Adress = "123 rue A",
//                 Capacity = 10,
//                 Area = 30,
//                 Groupe = "", // groupe vide
//             },
//             "La salle n'est pas au bon format"
//         },
//         new object[]
//         {
//             new Room
//             {
//                 Name = "Salle Test",
//                 Adress = "123 rue A",
//                 Capacity = 99999, // trop grande capacité
//                 Area = 30,
//                 Groupe = Groupes.AllowedGroupes[0],
//             },
//             "La salle n'est pas au bon format"
//         },
//         new object[]
//         {
//             new Room
//             {
//                 Name = "Salle Test",
//                 Adress = "123 rue A",
//                 Capacity = 10,
//                 Area = 300000, // trop grande superficie
//                 Groupe = Groupes.AllowedGroupes[0],
//             },
//             "La salle n'est pas au bon format"
//         },
//     };
//     [Theory]
//     [MemberData(nameof(InvalidRoomsUpdate))]
//     public void TestUpdateRoomBadFormat(Room invalidRoom, string expectedMessage)
//     {
//         // Initialisation
//         var room = new Room
//         {
//             Name = "UpdateRoom 1",
//             Adress = "adresse",
//             Capacity = 10,
//             Area = 20,
//             Groupe = "Petite Réunion",
//         };

//         _context_api.Rooms.Add(room);
//         _context_api.SaveChanges();
//         var rooms = _context_api.Rooms.ToList();

//         // Action
//         var exception = Assert.Throws<ArgumentException>(() =>
//         {
//             invalidRoom.Id = rooms[0].Id;
//             _roomService.UpdateRoom(invalidRoom, null);
//         });

//         // Tests
//         Assert.Equal(expectedMessage, exception.Message);
//     }

//     [Fact]
//     public void TestUpdateRoomNotExist()
//     {
//         // Initialisation

//         // Action
//         var roomUpdate = new Room
//         {
//             Id = 1,
//             Name = "",
//             Adress = "",
//             Capacity = 10000,
//             Area = 200000,
//             Groupe = "Groupe Bidon",
//         };

//         var exception = Assert.Throws<KeyNotFoundException>(() =>
//         {
//             _roomService.UpdateRoom(roomUpdate, null);
//         });

//         // Tests
//         Assert.Equal("La salle que vous voulez modifier n'a pas été trouvée.",
//         exception.Message);

//         var rooms = _context_api.Rooms.ToList();
//         Assert.Empty(rooms);
//     }

//     [Fact]
//     public void TestDeleteRoomNotExist()
//     {
//         // Initialisation

//         // Action
//         var exception = Assert.Throws<KeyNotFoundException>(() =>
//         {
//             _roomService.DeleteRoom(1);
//         });

//         // Tests
//         Assert.Equal("La salle que vous voulez supprimer n'a pas été trouvée.",
//         exception.Message);
//     }

// }