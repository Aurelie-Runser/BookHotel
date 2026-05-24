using Xunit;
using Moq;
using BookHotelApi.Models;
using BookHotel.UnitTests.BookingServiceBase;

namespace BookHotel.UnitTests;

public class BookingService_GetBookingsTests : BookingServiceTestBase
{
    [Fact]
    public void GetBookings_Should_Return_List()
    {
        // ARRANGE
        BookingRepoMock.Setup(r => r.GetBookings())
            .Returns(new List<Booking>
            {
                new Booking { BookingId = 1 }
            });

        // ACT
        var result = Service.GetBookings();

        // ASSERT
        Assert.NotNull(result);
        Assert.Single(result);
    }

    [Fact]
    public void GetBookings_Should_Return_Null()
    {
        // ARRANGE
        BookingRepoMock.Setup(r => r.GetBookings())
            .Returns((List<Booking>?)null);

        // ACT
        var result = Service.GetBookings();

        // ASSERT
        Assert.Null(result);
    }
}