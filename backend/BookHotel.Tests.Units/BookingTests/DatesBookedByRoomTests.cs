using Xunit;
using BookHotelApi.Models;
using BookHotel.UnitTests.BookingServiceBase;
using System.Collections.Generic;

namespace BookHotel.UnitTests;

public class BookingService_DatesBookedByRoomTests : BookingServiceTestBase
{
    [Fact]
    public void DatesBookedByRoom_Should_Return_List()
    {
        // ARRANGE
        RoomRepoMock.Setup(r => r.GetAvailableRoomById(1))
            .Returns(new Room());

        BookingRepoMock.Setup(r => r.DatesBookedByRoom(1))
            .Returns(new List<DateOnly> { DateOnly.FromDateTime(DateTime.UtcNow) });

        // ACT
        var result = Service.DatesBookedByRoom(1);

        // ASSERT
        Assert.NotNull(result);
    }

    [Fact]
    public void DatesBookedByRoom_Should_Return_Null()
    {
        // ARRANGE
        RoomRepoMock.Setup(r => r.GetAvailableRoomById(1))
            .Returns(new Room());

        BookingRepoMock.Setup(r => r.DatesBookedByRoom(1))
            .Returns(new List<DateOnly>());

        // ACT
        var result = Service.DatesBookedByRoom(1);

        // ASSERT
        Assert.Null(result);
    }
}