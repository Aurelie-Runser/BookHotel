using Microsoft.EntityFrameworkCore;
using BookHotelApi.Data;
using BookHotelApi.Services;
using BookHotelApi.Repository;
using BookHotelApi.Models;
using BookHotelApi.DTOs;
using Org.BouncyCastle.Bcpg;

namespace IntegrationTests;

public class BookingIntegrationTests : IClassFixture<DatabaseFixture>, IDisposable
{
    private readonly BookHotelApiContext _context_api;
    private readonly UserService _userService;
    private readonly RoomService _roomService;
    private readonly BookingService _bookingService;

    public BookingIntegrationTests(DatabaseFixture fixture)
    {

        var options = new DbContextOptionsBuilder<BookHotelApiContext>()
            .UseNpgsql(fixture._connectionString)
            .Options;

        _context_api = new BookHotelApiContext(options);

        _userService = new UserService(new UserRepo(_context_api), new RoleRepo(_context_api));
        _roomService = new RoomService(new RoomRepo(_context_api));
        _bookingService = new BookingService(new BookingRepo(_context_api), new RoomRepo(_context_api));
    }

    public void Dispose()
    {
        _context_api.Bookings.RemoveRange(_context_api.Bookings.ToList());
        _context_api.Rooms.RemoveRange(_context_api.Rooms.ToList());
        _context_api.Users.RemoveRange(_context_api.Users.ToList());
        _context_api.SaveChanges();
    }

    [Fact]
    public async Task TestGetBookingsReturnsItemsWhenExist()
    {
        // Initialisation
        var user = new User
        {
            UserLastname = "Lastname",
            UserFirstname = "Firstname",
            UserEmail = "user@example.com",
            UserPassword = "password"
        };
        _context_api.Users.Add(user);

        var room = new Room
        {
            RoomName = "Room Name 1",
            RoomDescription = "Description",
            RoomPrice = 7,
            RoomCapacity = 3,
            RoomStar = 5,
            RoomIsOpen = true
        };
        _context_api.Rooms.Add(room);

        await _context_api.SaveChangesAsync();

        var booking = new Booking
        {
            BookingStartDate = DateTime.UtcNow.AddDays(1),
            BookingEndDate = DateTime.UtcNow.AddDays(2),
            BookingRoomId = room.RoomId,
            BookingUserId = user.UserId
        };
        _context_api.Bookings.Add(booking);
        await _context_api.SaveChangesAsync();

        // Action
        var bookings = _bookingService.GetBookings();

        // Tests
        Assert.NotNull(bookings);
        Assert.NotEmpty(bookings);
        Assert.Contains(bookings, b => b.BookingId == booking.BookingId);
    }


    [Fact]
    public async Task TestGetBookingsByUserId()
    {
        // Initialisation
        var user = new User
        {
            UserLastname = "Doe",
            UserFirstname = "John",
            UserEmail = "john@example.com",
            UserPassword = "pwd"
        };
        _context_api.Users.Add(user);

        var room = new Room
        {
            RoomName = "Room A",
            RoomDescription = "Desc",
            RoomPrice = 50,
            RoomCapacity = 2,
            RoomStar = 3,
            RoomIsOpen = true
        };
        _context_api.Rooms.Add(room);

        await _context_api.SaveChangesAsync();

        var booking = new Booking
        {
            BookingStartDate = DateTime.UtcNow.AddDays(1),
            BookingEndDate = DateTime.UtcNow.AddDays(2),
            BookingRoomId = room.RoomId,
            BookingUserId = user.UserId
        };
        _context_api.Bookings.Add(booking);

        await _context_api.SaveChangesAsync();

        // Action
        var bookings = _bookingService.GetBookingsByUserId(user.UserId);

        // Assertions
        Assert.NotNull(bookings);
        Assert.Single(bookings);
        Assert.Equal(room.RoomName, bookings[0].BookingRoomName);
        Assert.Equal(user.UserFirstname + ' ' + user.UserLastname, bookings[0].BookingUserName);
    }

    [Fact]
    public async Task TestGetBookingById()
    {
        // Initialisation
        var user = new User
        {
            UserLastname = "Doe",
            UserFirstname = "Jane",
            UserEmail = "jane@example.com",
            UserPassword = "pwd"
        };
        _context_api.Users.Add(user);

        var room = new Room
        {
            RoomName = "Room B",
            RoomDescription = "Desc",
            RoomPrice = 80,
            RoomCapacity = 4,
            RoomStar = 4,
            RoomIsOpen = true
        };
        _context_api.Rooms.Add(room);

        await _context_api.SaveChangesAsync();

        var booking = new Booking
        {
            BookingStartDate = DateTime.UtcNow.AddDays(3),
            BookingEndDate = DateTime.UtcNow.AddDays(4),
            BookingRoomId = room.RoomId,
            BookingUserId = user.UserId
        };
        _context_api.Bookings.Add(booking);
        await _context_api.SaveChangesAsync();

        // Action
        var result = _bookingService.GetBookingById(booking.BookingId);

        // Assertions
        Assert.NotNull(result);
        Assert.Equal(booking.BookingId, result.BookingId);
        Assert.Equal(room.RoomName, result.BookingRoomName);
    }


    [Fact]
    public async Task TestAddBooking()
    {
        // Initialisation
        var user = new User
        {
            UserLastname = "Lastname",
            UserFirstname = "Firstname",
            UserEmail = "user@example.com",
            UserPassword = "password"
        };
        _context_api.Users.Add(user);

        var room = new Room
        {
            RoomName = "Room Name 1",
            RoomDescription = "Description",
            RoomPrice = 7,
            RoomCapacity = 3,
            RoomStar = 5,
            RoomIsOpen = true
        };
        _context_api.Rooms.Add(room);

        await _context_api.SaveChangesAsync();

        var value_BookingStartDate = DateTime.UtcNow.AddDays(1);
        var value_BookingEndDate = DateTime.UtcNow.AddDays(2);
        var value_BookingRoomId = room.RoomId;
        var value_BookingUserId = user.UserId;


        // Action
        var booking1 = new BookingCreateDto
        {
            BookingStartDate = value_BookingStartDate,
            BookingEndDate = value_BookingEndDate,
            BookingRoomId = value_BookingRoomId
        };
        var bookingCreatedId = _bookingService.AddBooking(booking1, value_BookingUserId);

        // Tests
        var bookingCreated = await _context_api.Bookings.FirstOrDefaultAsync(b => b.BookingId == bookingCreatedId);

        Assert.NotNull(bookingCreated);
        Assert.Equal(value_BookingStartDate, bookingCreated.BookingStartDate);
        Assert.Equal(value_BookingEndDate, bookingCreated.BookingEndDate);
        Assert.Equal(value_BookingRoomId, bookingCreated.BookingRoomId);
        Assert.Equal(value_BookingUserId, bookingCreated.BookingUserId);
    }

    [Fact]
    public async Task TestUpdateBooking()
    {
        // Initialisation
        var user = new User
        {
            UserLastname = "User",
            UserFirstname = "One",
            UserEmail = "user1@example.com",
            UserPassword = "pwd"
        };
        _context_api.Users.Add(user);

        var room1 = new Room
        {
            RoomName = "Room C",
            RoomDescription = "Desc",
            RoomPrice = 70,
            RoomCapacity = 3,
            RoomStar = 4,
            RoomIsOpen = true
        };
        var room2 = new Room
        {
            RoomName = "Room D",
            RoomDescription = "Desc",
            RoomPrice = 90,
            RoomCapacity = 2,
            RoomStar = 5,
            RoomIsOpen = true
        };
        _context_api.Rooms.AddRange(room1, room2);

        await _context_api.SaveChangesAsync();

        var booking = new Booking
        {
            BookingStartDate = DateTime.UtcNow.AddDays(5),
            BookingEndDate = DateTime.UtcNow.AddDays(6),
            BookingRoomId = room1.RoomId,
            BookingUserId = user.UserId
        };
        _context_api.Bookings.Add(booking);
        await _context_api.SaveChangesAsync();

        // DTO de mise à jour
        var updateDto = new BookingUpdateDto
        {
            BookingId = booking.BookingId,
            BookingStartDate = DateTime.UtcNow.AddDays(6),
            BookingEndDate = DateTime.UtcNow.AddDays(7),
            BookingRoomId = room2.RoomId
        };

        // Action
        _bookingService.UpdateBooking(updateDto, user.UserId);

        var bookingUpdated = await _context_api.Bookings.FirstOrDefaultAsync(b => b.BookingId == booking.BookingId);

        // Assertions
        Assert.NotNull(bookingUpdated);
        Assert.Equal(updateDto.BookingRoomId, bookingUpdated.BookingRoomId);
        Assert.Equal(updateDto.BookingStartDate, bookingUpdated.BookingStartDate);
        Assert.Equal(updateDto.BookingEndDate, bookingUpdated.BookingEndDate);
    }

    [Fact]
    public async Task TestDeleteBooking()
    {
        // Initialisation
        var user = new User
        {
            UserLastname = "Del",
            UserFirstname = "User",
            UserEmail = "del@example.com",
            UserPassword = "pwd"
        };
        _context_api.Users.Add(user);

        var room = new Room
        {
            RoomName = "Room E",
            RoomDescription = "Desc",
            RoomPrice = 100,
            RoomCapacity = 2,
            RoomStar = 5,
            RoomIsOpen = true
        };
        _context_api.Rooms.Add(room);

        await _context_api.SaveChangesAsync();

        var booking = new Booking
        {
            BookingStartDate = DateTime.UtcNow.AddDays(4),
            BookingEndDate = DateTime.UtcNow.AddDays(5),
            BookingRoomId = room.RoomId,
            BookingUserId = user.UserId
        };
        _context_api.Bookings.Add(booking);
        await _context_api.SaveChangesAsync();

        // Action
        _bookingService.DeleteBooking(booking.BookingId, user.UserId);

        var bookingsAfterDelete = await _context_api.Bookings.ToListAsync();

        // Assertions
        Assert.Empty(bookingsAfterDelete);
    }


}