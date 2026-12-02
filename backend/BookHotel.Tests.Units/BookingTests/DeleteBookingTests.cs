using Xunit;
using Moq;
using BookHotelApi.Models;
using BookHotel.UnitTests.BookingServiceBase;

namespace BookHotel.UnitTests;

public class BookingService_DeleteBookingTests : BookingServiceTestBase
{
    [Fact]
    public void DeleteBooking_Should_Succeed()
    {
        // ARRANGE
        var booking = new Booking
        {
            BookingId = 1,
            BookingUserId = 1,
            BookingStartDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10))
        };

        BookingRepoMock.Setup(r => r.GetBookingById(1))
            .Returns(booking);

        // ACT
        Service.DeleteBooking(1, 1);

        // ASSERT
        BookingRepoMock.Verify(r => r.DeleteBooking(booking), Times.Once);
    }

    [Fact]
    public void DeleteBooking_Should_Throw_When_Not_Owner()
    {
        // ARRANGE
        var booking = new Booking
        {
            BookingId = 1,
            BookingUserId = 2,
            BookingStartDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10))
        };

        BookingRepoMock.Setup(r => r.GetBookingById(1))
            .Returns(booking);

        // ACT + ASSERT
        Assert.Throws<InvalidOperationException>(() =>
            Service.DeleteBooking(1, 1));
    }
}