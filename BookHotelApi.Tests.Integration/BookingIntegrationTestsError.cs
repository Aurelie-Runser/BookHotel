using Microsoft.EntityFrameworkCore;
using BookHotelApi.Data;
using BookHotelApi.Services;
using BookHotelApi.Repository;
using BookHotelApi.Models;
using BookHotelApi.DTOs;

namespace IntegrationTests;

public class BookingIntegrationTestsError : IClassFixture<DatabaseFixture>, IDisposable
{
    private readonly BookHotelApiContext _context_api;
    private readonly BookingService _bookingService;
    private readonly RoomService _roomService;

    public BookingIntegrationTestsError(DatabaseFixture fixture)
    {
        var options = new DbContextOptionsBuilder<BookHotelApiContext>()
            .UseNpgsql(fixture._connectionString)
            .Options;

        _context_api = new BookHotelApiContext(options);

        _bookingService = new BookingService(_context_api, new BookingRepo(_context_api), new RoomRepo(_context_api), new AssociateService(new AssociateRepo(_context_api), new ExtraRepo(_context_api)));
        _roomService = new RoomService(new RoomRepo(_context_api));
    }

    // Helper : date lisible
    private static DateOnly D(int daysFromNow)
        => DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(daysFromNow));

    // -------------------------------------------------------------------------
    // HELPERS (évite toute duplication)
    // -------------------------------------------------------------------------

    private User CreateUser(string email = "user@test.com")
    {
        var user = new User
        {
            UserLastname = "Test",
            UserFirstname = "Test",
            UserEmail = email,
            UserPassword = "pwd"
        };
        _context_api.Users.Add(user);
        _context_api.SaveChanges();
        return user;
    }

    private Room CreateRoom(bool isOpen = true)
    {
        var room = new Room
        {
            RoomName = "Room",
            RoomIsOpen = isOpen,
            RoomPrice = 10,
            RoomCapacity = 1,
            RoomStar = 1
        };
        _context_api.Rooms.Add(room);
        _context_api.SaveChanges();
        return room;
    }

    private Booking CreateBooking(int userId, int roomId, DateOnly? start = null, DateOnly? end = null)
    {
        var booking = new Booking
        {
            BookingUserId = userId,
            BookingRoomId = roomId,
            BookingStartDate = start ?? D(2),
            BookingEndDate = end ?? D(3)
        };
        _context_api.Bookings.Add(booking);
        _context_api.SaveChanges();
        return booking;
    }

    public void Dispose()
    {
        _context_api.Bookings.RemoveRange(_context_api.Bookings.ToList());
        _context_api.Rooms.RemoveRange(_context_api.Rooms.ToList());
        _context_api.Users.RemoveRange(_context_api.Users.ToList());
        _context_api.SaveChanges();
    }

    // -------------------------------------------------------------------------
    // GET TESTS
    // -------------------------------------------------------------------------

    [Fact]
    public void TestGetBookingsEmpty()
    {
        var result = _bookingService.GetBookings();
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void TestGetBookingsByUserIdNoBookings()
    {
        var user = CreateUser();
        var result = _bookingService.GetBookingsByUserId(user.UserId);
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void TestGetBookingByIdNotExist()
    {
        Assert.Null(_bookingService.GetBookingById(999));
    }

    // -------------------------------------------------------------------------
    // ADD FAIL TESTS
    // -------------------------------------------------------------------------

    public static IEnumerable<object[]> InvalidBookingsAdd =>
    new List<object[]>
    {
        new object[]
        {
            new BookingCreateDto
            {
                BookingRoomId = 999,
                BookingStartDate = D(2),
                BookingEndDate = D(3)
            },
            "Cette chambre n'existe pas ou est fermée."
        },

        new object[]
        {
            new BookingCreateDto
            {
                BookingStartDate = D(2),
                BookingEndDate = D(3)
            },
            "Cette chambre n'existe pas ou est fermée."
        },
    };

    [Theory]
    [MemberData(nameof(InvalidBookingsAdd))]
    public void TestAddBookingInvalid(BookingCreateDto invalidBooking, string expectedMessage)
    {
        var user = CreateUser();
        var closedRoom = CreateRoom(isOpen: false);

        if (invalidBooking.BookingRoomId == 0)
            invalidBooking.BookingRoomId = closedRoom.RoomId;

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _bookingService.AddBooking(invalidBooking, user.UserId));

        Assert.Contains(expectedMessage, ex.InnerException.Message);
        Assert.Empty(_context_api.Bookings);
    }

    [Fact]
    public void TestAddBookingRoomAlreadyBooked()
    {
        var user = CreateUser();
        var room = CreateRoom(isOpen: true);

        CreateBooking(user.UserId, room.RoomId);

        var dto = new BookingCreateDto
        {
            BookingRoomId = room.RoomId,
                BookingStartDate = D(2),
                BookingEndDate = D(4)
        };

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _bookingService.AddBooking(dto, user.UserId));

        Assert.Contains("Cette chambre est déjà réservée pour ces dates.", ex.InnerException.Message);
        Assert.Equal(1, _context_api.Bookings.Count());
    }

    // -------------------------------------------------------------------------
    // UPDATE FAIL TESTS
    // -------------------------------------------------------------------------

    public static IEnumerable<object[]> InvalidBookingsUpdate =>
    new List<object[]>
    {
        new object[] { "NOT_EXIST", "Cette réservation n'existe pas." },
        new object[] { "NOT_OWNER", "Vous ne pouvez modifier que vos propres réservations." },
        new object[] { "ALREADY_STARTED", "Vous ne pouvez plus éditer cette réservation. Une réservation est éditable jusqu'à J-2." }
    };

    [Theory]
    [MemberData(nameof(InvalidBookingsUpdate))]
    public void TestUpdateBookingInvalid(string scenario, string expectedMessage)
    {
        var user1 = CreateUser("a@a.com");
        var user2 = CreateUser("b@b.com");

        var room = CreateRoom(true);

        Booking booking = scenario != "NOT_EXIST"
            ? CreateBooking(user1.UserId, room.RoomId)
            : null;

        var dto = new BookingUpdateDto
        {
            BookingId = booking?.BookingId ?? 999,
        };

        int caller = scenario == "NOT_OWNER" ? user2.UserId : user1.UserId;

        if (scenario == "ALREADY_STARTED")
            booking.BookingStartDate = D(-1);

        _context_api.SaveChanges();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _bookingService.UpdateBooking(dto, caller));

        Assert.Contains(expectedMessage, ex.InnerException.Message);
    }

    // -------------------------------------------------------------------------
    // DELETE FAIL TESTS
    // -------------------------------------------------------------------------

    public static IEnumerable<object[]> InvalidBookingsDelete =>
    new List<object[]>
    {
        new object[] { "NOT_EXIST", "La réservation n'existe pas." },
        new object[] { "NOT_OWNER", "Vous ne pouvez supprimer que vos propres réservations." },
        new object[] { "ALREADY_STARTED", "Vous ne pouvez plus éditer cette réservation. Une réservation est éditable jusqu'à J-2." },
    };

    [Theory]
    [MemberData(nameof(InvalidBookingsDelete))]
    public void TestDeleteBookingInvalid(string scenario, string expectedMessage)
    {
        var user1 = CreateUser("a@a.com");
        var user2 = CreateUser("b@b.com");
        var room = CreateRoom(true);

        Booking booking = scenario != "NOT_EXIST"
            ? CreateBooking(user1.UserId, room.RoomId)
            : null;

        int caller = scenario == "NOT_OWNER" ? user2.UserId : user1.UserId;

        if (scenario == "ALREADY_STARTED")
            booking.BookingStartDate = D(1);

        _context_api.SaveChanges();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _bookingService.DeleteBooking(scenario == "NOT_EXIST" ? 999 : booking.BookingId, caller));

        Assert.Contains(expectedMessage, ex.InnerException.Message);
    }
}
