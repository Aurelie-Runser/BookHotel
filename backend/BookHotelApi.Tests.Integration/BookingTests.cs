using Microsoft.EntityFrameworkCore;
using BookHotelApi.Data;
using BookHotelApi.DTOs;
using System.Net.Http.Json;
using System.Net;
using BookHotel.IntegrationTests.Helpers;
using BookHotelApi.Models;
using System.Text.Json;

namespace BookHotel.IntegrationTests;

public class BookingTests : IAsyncLifetime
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

    [Fact]
    public async void TestGetBookings()
    {
        // Initialisation
        var userOther = DefaultHelper.CreateUser(_context_api);
        var room = DefaultHelper.CreateRoom(_context_api);
        var booking1 = DefaultHelper.CreateBooking(_context_api, _userId, room.RoomId, 2);
        var booking2 = DefaultHelper.CreateBooking(_context_api, userOther.UserId, room.RoomId, 5);

        // Action

        var response = await _client.GetAsync("/booking");

        // tests
        var bookings = await response.Content.ReadFromJsonAsync<List<BookingDtoForList>>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(bookings);
        Assert.IsType<List<BookingDtoForList>>(bookings);
        Assert.Equal(booking1.BookingStartDate, bookings[0].BookingStartDate);
        Assert.Equal(booking1.BookingEndDate, bookings[0].BookingEndDate);
        Assert.Equal(room.RoomName, bookings[0].BookingRoomName);
        Assert.Equal(0, bookings[0].BookingExtrasNbr);

        Assert.Equal(booking2.BookingStartDate, bookings[1].BookingStartDate);
        Assert.Equal(booking2.BookingEndDate, bookings[1].BookingEndDate);
        Assert.Equal(room.RoomName, bookings[1].BookingRoomName);
        Assert.Equal(0, bookings[1].BookingExtrasNbr);
    }

    [Fact]
    public async void TestGetBookingsByUserId()
    {
        // Initialisation
        var userOther = DefaultHelper.CreateUser(_context_api);
        var room = DefaultHelper.CreateRoom(_context_api);
        var booking1 = DefaultHelper.CreateBooking(_context_api, _userId, room.RoomId, 2);
        var booking2 = DefaultHelper.CreateBooking(_context_api, userOther.UserId, room.RoomId, 5);

        // Action
        var response = await _client.GetAsync("/booking/user");

        // tests
        var bookings = await response.Content.ReadFromJsonAsync<List<BookingDtoForList>>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Single(bookings!);
        Assert.IsType<List<BookingDtoForList>>(bookings);
        Assert.Equal(booking1.BookingStartDate, bookings[0].BookingStartDate);
        Assert.Equal(booking1.BookingEndDate, bookings[0].BookingEndDate);
        Assert.Equal(room.RoomName, bookings[0].BookingRoomName);
        Assert.Equal(0, bookings[0].BookingExtrasNbr);
    }

    [Fact]
    public async void TestGetBookingById()
    {
        var room = DefaultHelper.CreateRoom(_context_api);
        var booking = DefaultHelper.CreateBooking(_context_api, _userId, room.RoomId, 2);

        // Action
        var response = await _client.GetAsync($"/booking/{booking.BookingId}");

        // tests
        var bookingGet = await response.Content.ReadFromJsonAsync<BookingDto>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(bookingGet);
        Assert.IsType<BookingDto>(bookingGet);
        Assert.Equal(booking.BookingStartDate, bookingGet!.BookingStartDate);
        Assert.Equal(booking.BookingEndDate, bookingGet!.BookingEndDate);
        Assert.Null(bookingGet.BookingExtras);
    }

    [Fact]
    public async Task TestAddBooking()
    {
        // Initialisations
        var room = DefaultHelper.CreateRoom(_context_api);

        BookingCreateDto newBooking = new BookingCreateDto
        {
            BookingStartDate = DefaultHelper.DateInDays(10),
            BookingEndDate = DefaultHelper.DateInDays(12),
            BookingRoomId = room.RoomId,
            ExtrasId = new List<int>()
        };

        // Action
        var response = await _client.PostAsJsonAsync("/booking", newBooking);

        // Tests

        // Confirme le booking en utilisant la même session
        var json = await response.Content.ReadAsStringAsync();
        var document = JsonDocument.Parse(json);

        var sessionId = document.RootElement.GetProperty("sessionId").GetString();
        var checkoutUrl = document.RootElement.GetProperty("checkoutUrl").GetString();

        var confirmResponse = await _client.GetAsync($"/booking/confirm?session_id={sessionId}");
        confirmResponse.EnsureSuccessStatusCode();
        var confirmJson = await confirmResponse.Content.ReadAsStringAsync();

        // Vérifier que la réservation a été créée en base
        var bookingCreated = await _context_api.Bookings.AsNoTracking()
            .FirstOrDefaultAsync(b => b.BookingStripeSessionId == sessionId);

        Assert.NotNull(bookingCreated);
        Assert.Equal(newBooking.BookingStartDate, bookingCreated.BookingStartDate);
        Assert.Equal(newBooking.BookingEndDate, bookingCreated.BookingEndDate);
        Assert.Equal(newBooking.BookingRoomId, bookingCreated.BookingRoomId);
        Assert.Equal("paid", bookingCreated.BookingPaymentStatus);
    }

    [Fact]
    public async Task TestAddBookingWithExtras()
    {
        // Initialisation
        var room = DefaultHelper.CreateRoom(_context_api);
        var extra1 = DefaultHelper.CreateExtra(_context_api, "Extra 1");
        var extra2 = DefaultHelper.CreateExtra(_context_api, "Extra 2");

        BookingCreateDto newBooking = new BookingCreateDto
        {
            BookingStartDate = DefaultHelper.DateInDays(10),
            BookingEndDate = DefaultHelper.DateInDays(12),
            BookingRoomId = room.RoomId,
            ExtrasId = new List<int> { extra1.ExtraId, extra2.ExtraId }
        };

        // Action
        var response = await _client.PostAsJsonAsync("/booking", newBooking);
        
        // Tests
        
        // Confirme le booking en utilisant la même session
        var json = await response.Content.ReadAsStringAsync();
        var document = JsonDocument.Parse(json);

        var sessionId = document.RootElement.GetProperty("sessionId").GetString();
        var checkoutUrl = document.RootElement.GetProperty("checkoutUrl").GetString();

        var confirmResponse = await _client.GetAsync($"/booking/confirm?session_id={sessionId}");
        confirmResponse.EnsureSuccessStatusCode();
        var confirmJson = await confirmResponse.Content.ReadAsStringAsync();

        // Vérifier la réservation en base
        var bookingCreated = await _context_api.Bookings.AsNoTracking()
            .Include(b => b.Associates)
                .ThenInclude(a => a.Extra)
            .FirstOrDefaultAsync(b => b.BookingStripeSessionId == sessionId);

        Assert.NotNull(bookingCreated);
        Assert.Equal(newBooking.BookingStartDate, bookingCreated.BookingStartDate);
        Assert.Equal(newBooking.BookingEndDate, bookingCreated.BookingEndDate);
        Assert.Equal(newBooking.BookingRoomId, bookingCreated.BookingRoomId);

        Assert.NotEmpty(bookingCreated.Associates);

        var extraNames = bookingCreated.Associates
            .Select(a => a.Extra!.ExtraName)
            .ToList();

        Assert.Contains(extra1.ExtraName, extraNames);
        Assert.Contains(extra2.ExtraName, extraNames);
        Assert.Equal(2, extraNames.Count);
    }

    [Fact]
    public async void TestUpdateBooking()
    {
        // Initialisation
        var room = DefaultHelper.CreateRoom(_context_api);
        var extra1 = DefaultHelper.CreateExtra(_context_api, "Extra 1");
        var extra2 = DefaultHelper.CreateExtra(_context_api, "Extra 2");
        var booking = DefaultHelper.CreateBooking(_context_api, _userId, room.RoomId, 10);
        DefaultHelper.AddExtrasToBooking(_context_api, booking.BookingId, extra1.ExtraId);

        var bookingUpdate = new BookingUpdateDto
        {
            BookingId = booking.BookingId,
            ExtrasId = [extra1.ExtraId, extra2.ExtraId]
        };

        // Tests
        // On vérifie qu'il n'y a qu'un extra pour la reservaiton
        var bookingBeforeUpdate = await _context_api.Bookings.AsNoTracking()
            .Include(b => b.Associates)
                .ThenInclude(a => a.Extra)
            .FirstOrDefaultAsync(b => b.BookingId == booking.BookingId);

        Assert.Single(bookingBeforeUpdate!.Associates);

        // Action
        var response = await _client.PutAsJsonAsync($"/booking", bookingUpdate);

        // Tests
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var bookingsUpdated = await _context_api.Bookings.AsNoTracking()
            .Include(b => b.Associates)
                .ThenInclude(a => a.Extra)
            .FirstOrDefaultAsync(b => b.BookingId == booking.BookingId);

        // On vérifie que le 2eme extra a bien été ajouté
        Assert.Equal(2, bookingsUpdated!.Associates.Count);

        var extraNames = bookingsUpdated.Associates
            .Select(a => a.Extra!.ExtraName)
            .ToList();

        Assert.Contains(extra1.ExtraName, extraNames);
        Assert.Contains(extra2.ExtraName, extraNames);
        Assert.Equal(2, extraNames.Count);

    }

    [Fact]
    public async Task TestDeleteBooking()
    {
        // Initialisation
        var room = DefaultHelper.CreateRoom(_context_api);
        var booking = DefaultHelper.CreateBooking(_context_api, _userId, room.RoomId, 10);

        // Action
        var response = await _client.DeleteAsync($"/booking/{booking.BookingId}");

        // // Tests
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var bookingsEmpty = await _context_api.Bookings.AsNoTracking().ToListAsync();
        Assert.Empty(bookingsEmpty);
    }

    [Fact]
    public async Task TestDeleteBookingWithExtras()
    {
        // Initialisation
        var room = DefaultHelper.CreateRoom(_context_api);
        var extra1 = DefaultHelper.CreateExtra(_context_api, "Extra 1");
        var extra2 = DefaultHelper.CreateExtra(_context_api, "Extra 2");
        var booking = DefaultHelper.CreateBooking(_context_api, _userId, room.RoomId, 10);
        DefaultHelper.AddExtrasToBooking(_context_api, booking.BookingId, extra1.ExtraId);
        DefaultHelper.AddExtrasToBooking(_context_api, booking.BookingId, extra2.ExtraId);

        // Action
        var response = await _client.DeleteAsync($"/booking/{booking.BookingId}");

        // // Tests
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var bookingsList = await _context_api.Bookings.AsNoTracking().ToListAsync();
        Assert.Empty(bookingsList);

        var associatesList = await _context_api.Associates.AsNoTracking().ToListAsync();
        Assert.Empty(associatesList);

        var extrasList = await _context_api.Extras.AsNoTracking().ToListAsync();
        Assert.Equal(2, extrasList.Count);
    }

}
