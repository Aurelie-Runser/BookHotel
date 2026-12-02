using Xunit;
using Moq;
using BookHotelApi.Models;
using BookHotel.UnitTests.BookingServiceBase;

namespace BookHotel.UnitTests;

public class BookingService_GetBookingByIdTests : BookingServiceTestBase
{
    [Fact]
    public void Success()
    {
        BookingRepoMock.Setup(r => r.GetBookingById(1))
            .Returns(new Booking
            {
                BookingId = 1,
                BookingUserId = 1
            });

        var result = Service.GetBookingById(1, 1);

        Assert.NotNull(result);
        Assert.Equal(1, result!.BookingId);
    }

    [Fact]
    public void Null()
    {
        BookingRepoMock.Setup(r => r.GetBookingById(It.IsAny<int>()))
            .Returns((Booking?)null);

        var result = Service.GetBookingById(1, 1);

        Assert.Null(result);
    }

    [Fact]
    public void ThrowsUnauthorizedAccessException_WhenUserDoesNotOwnBooking()
    {
        BookingRepoMock.Setup(r => r.GetBookingById(1))
            .Returns(new Booking
            {
                BookingId = 1,
                BookingUserId = 2
            });

        var exception = Assert.Throws<UnauthorizedAccessException>(
            () => Service.GetBookingById(1, 1));

        Assert.Equal(
            "Vous n'avez pas les droits pour consulter cette réservation.",
            exception.Message);
    }
}