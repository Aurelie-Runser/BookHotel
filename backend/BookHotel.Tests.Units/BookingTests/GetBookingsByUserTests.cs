using Xunit;
using Moq;
using BookHotelApi.Models;
using BookHotel.UnitTests.BookingServiceBase;

namespace BookHotel.UnitTests;
public class BookingService_GetBookingsByUserTests : BookingServiceTestBase
{
    [Fact]
    public void Success()
    {
        BookingRepoMock.Setup(r => r.GetBookingsByUserId(1))
            .Returns(new List<Booking> { new Booking { BookingId = 1 } });

        var result = Service.GetBookingsByUserId(1);

        Assert.NotNull(result);
    }

    [Fact]
    public void Null()
    {
        BookingRepoMock.Setup(r => r.GetBookingsByUserId(It.IsAny<int>()))
            .Returns((List<Booking>?)null);

        var result = Service.GetBookingsByUserId(1);

        Assert.Null(result);
    }
}