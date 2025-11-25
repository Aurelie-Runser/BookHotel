using Microsoft.EntityFrameworkCore;
using BookHotelApi.Data;
using BookHotelApi.Services;
using BookHotelApi.Repository;
using BookHotelApi.Models;
using BookHotelApi.DTOs;
using System.ComponentModel.DataAnnotations;

namespace IntegrationTests;

public class RoomIntegrationTestsError : IClassFixture<DatabaseFixture>, IDisposable
{
    private readonly BookHotelApiContext _context_api;
    private readonly RoomService _roomService;

    public RoomIntegrationTestsError(DatabaseFixture fixture)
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
    public void TestReadOneRoomNotExist()
    {
        // Initialisation  

        // Action
        var room = _roomService.GetRoomById(999);

        // Tests
        Assert.Null(room);
    }

    [Fact]
    public void TestAddRoomWithSameName()
    {
        // Initialisation
        var room1 = new Room
        {
            RoomName = "Chambre Duplicate",
            RoomDescription = "Description 1",
            RoomPicture = null,
            RoomPrice = 100,
            RoomCapacity = 2,
            RoomStar = 3,
            RoomIsOpen = true
        };
        _context_api.Rooms.Add(room1);
        _context_api.SaveChanges();

        // Action
        var newRoom = new RoomCreateDto
        {
            RoomName = "Chambre Duplicate", // même nom
            RoomDescription = "Description 2",
            RoomPrice = 150,
            RoomCapacity = 3,
            RoomStar = 4,
            RoomIsOpen = true
        };

        var exception = Assert.Throws<InvalidOperationException>(() =>
        {
            _roomService.AddRoom(newRoom);
        });

        // Tests
        Assert.Equal("Une erreur a été rencontrée lors de la création de la chambre.", exception.Message);
        Assert.NotNull(exception.InnerException);
        Assert.Contains("Une chambre avec le même nom existe déjà.", exception.InnerException.Message);

        var rooms = _context_api.Rooms.ToList();
        Assert.Single(rooms); // Une seule chambre doit exister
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
            },
            "Le nom doit contenir entre 3 et 20 caractères."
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
            },
            "Le nom doit contenir entre 3 et 20 caractères."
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
            },
            "Le nom est requis."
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
            },
            "La description doit contenir entre 5 et 100 caractères."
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
            },
            "La description est requise."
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
            },
            "Le prix doit être positif"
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
            },
            "Le prix doit être positif"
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
            },
            "La capacité doit être entre 1 et 20"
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
            },
            "La capacité doit être entre 1 et 20"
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
            },
            "Une chambre ne peut avoir une note qu'entre 1 et 5 compris."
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
            },
            "Une chambre ne peut avoir une note qu'entre 1 et 5 compris."
        },
    };

    [Theory]
    [MemberData(nameof(InvalidRoomsCreate))]
    public void TestAddRoomBadFormat(RoomCreateDto invalidRoom, string expectedErrorMessage)
    {
        // Initialisation
        var validationContext = new ValidationContext(invalidRoom);
        var validationResults = new List<ValidationResult>();

        // Action
        var isValid = Validator.TryValidateObject(invalidRoom, validationContext, validationResults, true);

        // Tests
        Assert.False(isValid, "La validation devrait échouer");
        Assert.NotEmpty(validationResults);
        
        var errorMessage = validationResults.First().ErrorMessage;
        Assert.NotNull(errorMessage);
        Assert.Contains(expectedErrorMessage, errorMessage);

        // Vérifier qu'aucune chambre n'a été créée
        var rooms = _context_api.Rooms.ToList();
        Assert.Empty(rooms);
    }

    [Fact]
    public void TestUpdateRoomNotExist()
    {
        // Initialisation

        // Action
        var roomUpdate = new RoomUpdateDto
        {
            RoomName = "Room inexistante",
            RoomDescription = "Description",
            RoomPrice = 100,
            RoomCapacity = 2,
            RoomStar = 3,
            RoomIsOpen = true
        };

        var exception = Assert.Throws<InvalidOperationException>(() =>
        {
            _roomService.UpdateRoom(999, roomUpdate);
        });

        // Tests
        Assert.Equal("Une erreur a été rencontrée lors de la mise à jour de la chambre.", exception.Message);
        Assert.NotNull(exception.InnerException);
        Assert.Contains("La chambre n'existe pas.", exception.InnerException.Message);

        var rooms = _context_api.Rooms.ToList();
        Assert.Empty(rooms);
    }

    public static IEnumerable<object[]> InvalidRoomsUpdate =>
    new List<object[]>
    {
        new object[]
        {
            new RoomUpdateDto
            {
                RoomName = "AB", // nom trop court (min 3)
                RoomDescription = "Description valide",
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            },
            "Le nom doit contenir entre 3 et 20 caractères."
        },
        new object[]
        {
            new RoomUpdateDto
            {
                RoomName = "", // nom vide
                RoomDescription = "Description valide",
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            },
            "Le nom est requis."
        },
        new object[]
        {
            new RoomUpdateDto
            {
                RoomName = "Nom valide",
                RoomDescription = "Desc", // description trop courte (min 5)
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            },
            "La description doit contenir entre 5 et 100 caractères."
        },
        new object[]
        {
            new RoomUpdateDto
            {
                RoomName = "Nom valide",
                RoomDescription = "", // description vide
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            },
            "La description est requise."
        },
        new object[]
        {
            new RoomUpdateDto
            {
                RoomName = "Nom valide",
                RoomDescription = "Description valide",
                RoomPrice = 0, // prix invalide
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            },
            "Le prix doit être positif"
        },
        new object[]
        {
            new RoomUpdateDto
            {
                RoomName = "Nom valide",
                RoomDescription = "Description valide",
                RoomPrice = -50, // prix négatif
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            },
            "Le prix doit être positif"
        },
        new object[]
        {
            new RoomUpdateDto
            {
                RoomName = "Nom valide",
                RoomDescription = "Description valide",
                RoomPrice = 100,
                RoomCapacity = 0, // capacité invalide
                RoomStar = 3,
                RoomIsOpen = true
            },
            "La capacité doit être entre 1 et 20"
        },
        new object[]
        {
            new RoomUpdateDto
            {
                RoomName = "Nom valide",
                RoomDescription = "Description valide",
                RoomPrice = 100,
                RoomCapacity = 25, // capacité trop grande (max 20)
                RoomStar = 3,
                RoomIsOpen = true
            },
            "La capacité doit être entre 1 et 20"
        },
        new object[]
        {
            new RoomUpdateDto
            {
                RoomName = "Nom valide",
                RoomDescription = "Description valide",
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 0, // étoiles invalides (min 1)
                RoomIsOpen = true
            },
            "Une chambre ne peut avoir une note qu'entre 1 et 5 compris."
        },
        new object[]
        {
            new RoomUpdateDto
            {
                RoomName = "Nom valide",
                RoomDescription = "Description valide",
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 6, // étoiles invalides (max 5)
                RoomIsOpen = true
            },
            "Une chambre ne peut avoir une note qu'entre 1 et 5 compris."
        },
    };

    [Theory]
    [MemberData(nameof(InvalidRoomsUpdate))]
    public void TestUpdateRoomBadFormat(RoomUpdateDto invalidRoom, string expectedErrorMessage)
    {
        // Initialisation
        var validationContext = new ValidationContext(invalidRoom);
        var validationResults = new List<ValidationResult>();

        // Action
        var isValid = Validator.TryValidateObject(invalidRoom, validationContext, validationResults, true);

        // Tests
        Assert.False(isValid, "La validation devrait échouer");
        Assert.NotEmpty(validationResults);
        
        var errorMessage = validationResults.First().ErrorMessage;
        Assert.NotNull(errorMessage);
        Assert.Contains(expectedErrorMessage, errorMessage);
    }

    [Fact]
    public void TestDeleteRoomNotExist()
    {
        // Initialisation

        // Action
        var exception = Assert.Throws<InvalidOperationException>(() =>
        {
            _roomService.DeleteRoom(999);
        });

        // Tests
        Assert.Equal("Une erreur a été rencontrée lors de la suppression de la chambre.", exception.Message);
        Assert.NotNull(exception.InnerException);
        Assert.Contains("La chambre n'existe pas.", exception.InnerException.Message);
    }

}
