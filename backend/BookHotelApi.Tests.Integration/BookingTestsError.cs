using Microsoft.EntityFrameworkCore;
using BookHotelApi.Data;
using BookHotelApi.DTOs;
using System.Net.Http.Json;
using System.Net;
using BookHotel.IntegrationTests.Helpers;
using BookHotelApi.Models;
using System.Text.Json;
using Microsoft.IdentityModel.Tokens;

namespace BookHotel.IntegrationTests;

public class BookingTestsError : IAsyncLifetime
{
    private TestDbFixture _fixture = new();
    private HttpClient _client = null!;
    private BookHotelApiContext _context_api = null!;
    private int _userId;

    public async Task InitializeAsync()
    {
        await _fixture.InitializeAsync();
        _context_api = _fixture.Context;
        _client = TestClientHelper.CreateTestClient(_fixture.Context);
        _userId = _fixture.TestUser.UserId;
    }

    public async Task DisposeAsync()
    {
        await _fixture.DisposeAsync();
        _client.Dispose();
    }

    public static IEnumerable<object[]> GetBookingsNull =>
    new List<object[]>
    {
        new object[] { "/booking" },
        new object[] { "/booking/user" },
        new object[] { "/booking/1" },
    };
    [Theory]
    [MemberData(nameof(GetBookingsNull))]
    public async void TestGetBookingsNull(string endpoint)
    {
        // Action
        var response = await _client.GetAsync(endpoint);

        // Tests
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task TestGetBookingNotUser()
    {
        // Initialisation
        var userOther = DefaultHelper.CreateUser(_context_api);
        var room = DefaultHelper.CreateRoom(_context_api);
        var booking = DefaultHelper.CreateBooking(_context_api, userOther.UserId, room.RoomId, 2);

        // Action
        var response = await _client.GetAsync($"/booking/{booking.BookingId}");

        // Tests
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    public static IEnumerable<object[]> InvalidBookingsAdd =>
    new List<object[]>
    {
        new object[]
        {
            new BookingCreateDto
            {
                BookingRoomId = 999,
                BookingStartDate = DefaultHelper.DateInDays(2),
                BookingEndDate = DefaultHelper.DateInDays(3),
                ExtrasId = []
            },
        },

        new object[]
        {
            new BookingCreateDto
            {
                BookingStartDate = DefaultHelper.DateInDays(2),
                BookingEndDate = DefaultHelper.DateInDays(1),
                ExtrasId = []
            },
        },

        new object[]
        {
            new BookingCreateDto
            {
                BookingStartDate = DefaultHelper.DateInDays(0),
                BookingEndDate = DefaultHelper.DateInDays(1),
                ExtrasId = []
            },
        },

        new object[]
        {
            new BookingCreateDto
            {
                BookingStartDate = DefaultHelper.DateInDays(2),
                BookingEndDate = DefaultHelper.DateInDays(3),
                ExtrasId = [1]
            },
        },
    };

    [Theory]
    [MemberData(nameof(InvalidBookingsAdd))]
    public async void TestAddBookingInvalid(BookingCreateDto invalidBooking)
    {
        // Initialisation
        var room = DefaultHelper.CreateRoom(_context_api);

        if (invalidBooking.BookingRoomId != 999)
            invalidBooking.BookingRoomId = room.RoomId;

        // Action
        var response = await _client.PostAsJsonAsync("/booking", invalidBooking);

        // Tests
        if (invalidBooking.BookingRoomId == 999 || !invalidBooking.ExtrasId.IsNullOrEmpty())
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        else
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var booking = _context_api.Bookings.AsNoTracking().ToList();
        Assert.Empty(booking);
    }

    [Fact]
    public async void TestAddBookingRoomAlreadyBooked()
    {
        // Initialisation
        var room = DefaultHelper.CreateRoom(_context_api);
        var booking = DefaultHelper.CreateBooking(_context_api, _userId, room.RoomId, 2);

        var newBooking = new BookingCreateDto
        {
            BookingRoomId = room.RoomId,
            BookingStartDate = DefaultHelper.DateInDays(2),
            BookingEndDate = DefaultHelper.DateInDays(3),
            ExtrasId = []
        };

        // Action
        var response = await _client.PostAsJsonAsync("/booking", newBooking);

        // Tests
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var bookings = _context_api.Bookings.AsNoTracking().ToList();
        Assert.Single(bookings);
    }

    [Fact]
    public async void TestUpdateBookingNotExist()
    {
        // Initialisation
        var bookingUpdate = new BookingUpdateDto
        {
            BookingId = 999,
            ExtrasId = []
        };

        // Action
        var response = await _client.PutAsJsonAsync($"/booking", bookingUpdate);

        // Tests
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var bookings = await _context_api.Bookings.AsNoTracking().ToListAsync();
        Assert.Empty(bookings);
    }

    [Fact]
    public async void TestUpdateBookingNotUser()
    {
        // Initialisation
        var userOther = DefaultHelper.CreateUser(_context_api);
        var room = DefaultHelper.CreateRoom(_context_api);
        var extra1 = DefaultHelper.CreateExtra(_context_api, "Extra 1");
        var extra2 = DefaultHelper.CreateExtra(_context_api, "Extra 2");
        var booking = DefaultHelper.CreateBooking(_context_api, userOther.UserId, room.RoomId, 10);
        DefaultHelper.AddExtrasToBooking(_context_api, booking.BookingId, extra1.ExtraId);

        var bookingUpdate = new BookingUpdateDto
        {
            BookingId = booking.BookingId,
            ExtrasId = [extra2.ExtraId]
        };

        // Action
        var response = await _client.PutAsJsonAsync($"/booking", bookingUpdate);

        // Tests
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var bookingsUpdated = await _context_api.Bookings.AsNoTracking()
            .Include(b => b.Associates)
                .ThenInclude(a => a.Extra)
            .FirstOrDefaultAsync(b => b.BookingId == booking.BookingId);

        var extraNames = bookingsUpdated!.Associates
            .Select(a => a.Extra!.ExtraName)
            .ToList();

        Assert.Single(extraNames);
        Assert.Contains(extra1.ExtraName, extraNames);
        Assert.DoesNotContain(extra2.ExtraName, extraNames);

    }

    [Fact]
    public async void TestUpdateBookingAlreadyFinish()
    {
        // Initialisation
        var room = DefaultHelper.CreateRoom(_context_api);
        var extra1 = DefaultHelper.CreateExtra(_context_api, "Extra 1");
        var booking = DefaultHelper.CreateBooking(_context_api, _userId, room.RoomId, 1);

        var bookingUpdate = new BookingUpdateDto
        {
            BookingId = booking.BookingId,
            ExtrasId = [extra1.ExtraId]
        };

        // Action
        var response = await _client.PutAsJsonAsync($"/booking", bookingUpdate);

        // Tests
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var associatesList = await _context_api.Associates.AsNoTracking().ToListAsync();
        Assert.Empty(associatesList);
    }

    [Fact]
    public async void TestDeleteBookingNotExist()
    {
        // Initialisation

        // Action
        var response = await _client.DeleteAsync($"/booking/999");

        // Tests
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var bookings = await _context_api.Bookings.AsNoTracking().ToListAsync();
        Assert.Empty(bookings);
    }

    [Fact]
    public async void TestDeleteBookingNotUser()
    {
        // Initialisation
        var userOther = DefaultHelper.CreateUser(_context_api);
        var room = DefaultHelper.CreateRoom(_context_api);
        var booking = DefaultHelper.CreateBooking(_context_api, userOther.UserId, room.RoomId, 2);

        // Action
        var response = await _client.DeleteAsync($"/booking/{booking.BookingId}");

        // Tests
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var bookings = await _context_api.Bookings.AsNoTracking().ToListAsync();
        Assert.Single(bookings);
    }

    [Fact]
    public async void TestDeleteBookingAlreadyFinish()
    {
        // Initialisation
        var room = DefaultHelper.CreateRoom(_context_api);
        var booking = DefaultHelper.CreateBooking(_context_api, _userId, room.RoomId, 1);

        // Action
        var response = await _client.DeleteAsync($"/booking/{booking.BookingId}");

        // Tests
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var bookings = await _context_api.Bookings.AsNoTracking().ToListAsync();
        Assert.Single(bookings);
    }

}
