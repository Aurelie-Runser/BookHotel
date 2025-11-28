using Microsoft.EntityFrameworkCore;
using BookHotelApi.Models;
using BookHotelApi.DTOs;
using BookHotelApi.Data;
using BookHotelApi.Services;
using BookHotelApi.Repository;

namespace IntegrationTests;

public class BookingIntegrationTests : IClassFixture<DatabaseFixture>, IDisposable
{
    private readonly BookHotelApiContext _context_api;
    private readonly BookingService _bookingService;
    private readonly RoomService _roomService;

    public BookingIntegrationTests(DatabaseFixture fixture)
    {
        var options = new DbContextOptionsBuilder<BookHotelApiContext>()
            .UseNpgsql(fixture._connectionString)
            .Options;

        _context_api = new BookHotelApiContext(options);

        _bookingService = new BookingService(_context_api, new BookingRepo(_context_api), new RoomRepo(_context_api), new AssociateService(new AssociateRepo(_context_api), new ExtraRepo(_context_api)));
        _roomService = new RoomService(new RoomRepo(_context_api));
    }

    public void Dispose()
    {
        _context_api.Associates.RemoveRange(_context_api.Associates.ToList());
        _context_api.Bookings.RemoveRange(_context_api.Bookings.ToList());
        _context_api.Extras.RemoveRange(_context_api.Extras.ToList());
        _context_api.Rooms.RemoveRange(_context_api.Rooms.ToList());
        _context_api.Users.RemoveRange(_context_api.Users.ToList());
        _context_api.SaveChanges();
    }

    // Helper : date lisible
    private static DateOnly D(int daysFromNow)
        => DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(daysFromNow));


    // ============================================================
    //  HELPERS DE CRÉATION D'ENTITÉS
    // ============================================================

    private User CreateUser(string firstname = "John", string lastname = "Doe")
    {
        var user = new User
        {
            UserFirstname = firstname,
            UserLastname = lastname,
            UserEmail = Guid.NewGuid().ToString() + "@test.com",
            UserPassword = "pwd"
        };

        _context_api.Users.Add(user);
        _context_api.SaveChanges();

        return user;
    }

    private Room CreateRoom(string name = "Room A")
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

    private Extra CreateExtra(string name = "Coffee")
    {
        var extra = new Extra
        {
            ExtraName = name,
            ExtraDescription = "Description",
            ExtraPrice = 3
        };

        _context_api.Extras.Add(extra);
        _context_api.SaveChanges();

        return extra;
    }

    private Booking CreateBooking(User user, Room room, int startOffset = 2, int endOffset = 3)
    {
        var booking = new Booking
        {
            BookingStartDate = D(startOffset),
            BookingEndDate = D(endOffset),
            BookingRoomId = room.RoomId,
            BookingUserId = user.UserId
        };

        _context_api.Bookings.Add(booking);
        _context_api.SaveChanges();

        return booking;
    }



    // ============================================================
    //  TEST : GetBookings()
    // ============================================================
    [Fact]
    public void TestGetBookingsReturnsItemsWhenExist()
    {
        // ARRANGE
        var user = CreateUser();
        var room = CreateRoom();
        CreateBooking(user, room);

        // ACT
        var bookings = _bookingService.GetBookings();

        // ASSERT
        Assert.NotNull(bookings);
        Assert.NotEmpty(bookings);
    }


    // ============================================================
    //  TEST : GetBookingsByUserId()
    // ============================================================
    [Fact]
    public void TestGetBookingsByUserId()
    {
        // ARRANGE
        var user = CreateUser("Mike", "Smith");
        var room = CreateRoom("Room B");
        CreateBooking(user, room);

        // ACT
        var bookings = _bookingService.GetBookingsByUserId(user.UserId);

        // ASSERT
        Assert.Single(bookings);
        Assert.Equal("Mike Smith", bookings[0].BookingUserName);
        Assert.Equal("Room B", bookings[0].BookingRoomName);
    }


    // ============================================================
    //  TEST : GetBookingById()
    // ============================================================
    [Fact]
    public void TestGetBookingById()
    {
        // ARRANGE
        var user = CreateUser();
        var room = CreateRoom("Room C");
        var booking = CreateBooking(user, room, 3, 4);

        // ACT
        var result = _bookingService.GetBookingById(booking.BookingId);

        // ASSERT
        Assert.NotNull(result);
        Assert.Equal("Room C", result.BookingRoomName);
    }


    // ============================================================
    //  TEST : AddBooking() avec Extras
    // ============================================================
    [Fact]
    public async Task TestAddBooking()
    {
        // ARRANGE
        var user = CreateUser();
        var room = CreateRoom();
        var extra = CreateExtra();

        var dto = new BookingCreateDto
        {
            BookingStartDate = D(2),
            BookingEndDate = D(3),
            BookingRoomId = room.RoomId,
            ExtrasId = new List<int> { extra.ExtraId }
        };

        // ACT
        var bookingId = _bookingService.AddBooking(dto, user.UserId);

        // ASSERT
        var booking = await _context_api.Bookings
            .Include(b => b.Associates)
            .FirstOrDefaultAsync(b => b.BookingId == bookingId);

        Assert.NotNull(booking);
        Assert.Single(booking.Associates);
        Assert.Equal(extra.ExtraId, booking.Associates.First().AssociateExtraId);
    }


    // ============================================================
    //  TEST : UpdateBooking() — add/remove extras
    // ============================================================
    [Fact]
    public void TestUpdateBooking()
    {
        // ARRANGE
        var user = CreateUser();
        var room = CreateRoom();

        var extra1 = CreateExtra("Coffee");
        var extra2 = CreateExtra("Tea");

        var booking = CreateBooking(user, room);

        var updateDto = new BookingUpdateDto
        {
            BookingId = booking.BookingId,
            ExtrasId = new List<int> { extra1.ExtraId, extra2.ExtraId }
        };

        // ACT
        _bookingService.UpdateBooking(updateDto, user.UserId);

        // ASSERT
        var updated = _context_api.Associates.Where(a => a.AssociateBookingId == booking.BookingId).ToList();
        Assert.Equal(2, updated.Count);
    }


    // ============================================================
    //  TEST : DeleteBooking() + Cascade delete des Associates
    // ============================================================
    [Fact]
    public async Task TestDeleteBooking()
    {
        // ARRANGE
        var user = CreateUser();
        var room = CreateRoom();
        var extra = CreateExtra();

        var booking = CreateBooking(user, room);

        _context_api.Associates.Add(new Associate
        {
            AssociateBookingId = booking.BookingId,
            AssociateExtraId = extra.ExtraId
        });
        await _context_api.SaveChangesAsync();

        // ACT
        _bookingService.DeleteBooking(booking.BookingId, user.UserId);

        // ASSERT
        Assert.False(_context_api.Bookings.Any());
        Assert.False(_context_api.Associates.Any());
    }
}
