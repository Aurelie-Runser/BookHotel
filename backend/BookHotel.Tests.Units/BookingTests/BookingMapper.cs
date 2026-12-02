using System.ComponentModel.DataAnnotations;
using BookHotelApi.DTOs;
using BookHotelApi.Models;
using Xunit;

namespace BookHotel.UnitTests;

public class BookingMapperTests
{
    [Fact]
    public void ToBookingDtoList_Should_Map_Correctly()
    {
        // ARRANGE
        var bookings = new List<Booking>
        {
            new Booking
            {
                BookingId = 1,
                BookingStartDate = new DateOnly(2026, 1, 1),
                BookingEndDate = new DateOnly(2026, 1, 5),
                BookingUser = new User
                {
                    UserFirstname = "Jean",
                    UserLastname = "Dupont"
                },
                BookingRoom = new Room
                {
                    RoomName = "Suite"
                },
                Associates = new List<Associate>
                {
                    new Associate(),
                    new Associate()
                }
            }
        };

        // ACT
        var result = BookingMapper.ToBookingDtoList(bookings);

        // ASSERT
        Assert.Single(result);
        Assert.Equal("Jean Dupont", result[0].BookingUserName);
        Assert.Equal("Suite", result[0].BookingRoomName);
        Assert.Equal(2, result[0].BookingExtrasNbr);
    }

    [Fact]
    public void ToBookingDtoList_Should_Return_Empty_List_When_Input_Is_Null_Or_Empty()
    {
        // ARRANGE
        var bookings = new List<Booking>();

        // ACT
        var result = BookingMapper.ToBookingDtoList(bookings);

        // ASSERT
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void ToBookingDto_Should_Map_All_Fields()
    {
        // ARRANGE
        var booking = new Booking
        {
            BookingId = 1,
            BookingStartDate = new DateOnly(2026, 1, 1),
            BookingEndDate = new DateOnly(2026, 1, 5),
            BookingTotalPrice = 150,
            BookingPaymentStatus = "Paid",
            BookingUser = new User
            {
                UserFirstname = "Jean",
                UserLastname = "Dupont"
            },
            BookingRoom = new Room
            {
                RoomName = "Suite"
            },
            Associates = new List<Associate>
            {
                new Associate
                {
                    Extra = new Extra
                    {
                        ExtraId = 1,
                        ExtraName = "Spa",
                        ExtraDescription = "Relax",
                        ExtraPrice = 20
                    }
                }
            }
        };

        // ACT
        var result = BookingMapper.ToBookingDto(booking);

        // ASSERT
        Assert.Equal(booking.BookingId, result.BookingId);
        Assert.Equal("Jean Dupont", result.BookingUserName);
        Assert.Equal("Suite", result.BookingRoomName);
        Assert.Equal(150, result.BookingTotalPrice);
        Assert.Equal("Paid", result.BookingPaymentStatus);
        Assert.NotNull(result.BookingExtras);
        Assert.Single(result.BookingExtras);
    }

    [Fact]
    public void ToBookingDto_Should_Handle_Null_User()
    {
        // ARRANGE
        var booking = new Booking
        {
            BookingId = 1,
            BookingStartDate = new DateOnly(2026, 1, 1),
            BookingEndDate = new DateOnly(2026, 1, 5),
            BookingUser = null,
            BookingRoom = new Room { RoomName = "Suite" },
            Associates = new List<Associate>(),
            BookingTotalPrice = 0,
            BookingPaymentStatus = "Pending"
        };

        // ACT
        var result = BookingMapper.ToBookingDto(booking);

        // ASSERT
        Assert.Equal("Utilisateur Supprimé", result.BookingUserName);
        Assert.Null(result.BookingExtras);
    }

    [Fact]
    public void ToBookingCreateDtoToEntity_Should_Map_Correctly()
    {
        // ARRANGE
        var dto = new BookingCreateDto
        {
            BookingStartDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2)),
            BookingEndDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5)),
            BookingRoomId = 1
        };

        // ACT
        var result = BookingMapper.ToBookingCreateDtoToEntity(dto, 10);

        // ASSERT
        Assert.Equal(dto.BookingStartDate, result.BookingStartDate);
        Assert.Equal(dto.BookingEndDate, result.BookingEndDate);
        Assert.Equal(dto.BookingRoomId, result.BookingRoomId);
        Assert.Equal(10, result.BookingUserId);
    }

    [Fact]
    public void BookingCreateDto_Should_Throw_When_StartDate_Is_After_EndDate()
    {
        // ARRANGE
        var dto = new BookingCreateDto
        {
            BookingStartDate = new DateOnly(2026, 1, 10),
            BookingEndDate = new DateOnly(2026, 1, 5),
            BookingRoomId = 1
        };

        // ACT + ASSERT
        Assert.Throws<ValidationException>(() =>
            BookingMapper.ToBookingCreateDtoToEntity(dto, 1));
    }

    [Fact]
    public void BookingCreateDto_Should_Throw_When_StartDate_Is_Too_Early()
    {
        // ARRANGE
        var dto = new BookingCreateDto
        {
            BookingStartDate = DateOnly.FromDateTime(DateTime.UtcNow), // trop tôt
            BookingEndDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5)),
            BookingRoomId = 1
        };

        // ACT + ASSERT
        Assert.Throws<ValidationException>(() =>
            BookingMapper.ToBookingCreateDtoToEntity(dto, 1));
    }
}