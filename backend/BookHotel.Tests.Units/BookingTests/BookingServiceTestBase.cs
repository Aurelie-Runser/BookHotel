using Moq;
using BookHotelApi.Repository.Interface;
using BookHotelApi.Services;
using BookHotelApi.Services.Interface;
using BookHotelApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace BookHotel.UnitTests.BookingServiceBase;

public abstract class BookingServiceTestBase
{
    protected readonly Mock<IBookingRepo> BookingRepoMock = new();
    protected readonly Mock<IRoomRepo> RoomRepoMock = new();
    protected readonly Mock<IExtraRepo> ExtraRepoMock = new();
    protected readonly Mock<IAssociateService> AssociateServiceMock = new();
    protected readonly Mock<IStripeService> StripeServiceMock = new();

    protected readonly BookingService Service;

    protected BookingServiceTestBase()
    {
        var dbContextMock = new Mock<BookHotelApiContext>(
            new DbContextOptions<BookHotelApiContext>());

        Service = new BookingService(
            dbContextMock.Object,
            BookingRepoMock.Object,
            RoomRepoMock.Object,
            ExtraRepoMock.Object,
            AssociateServiceMock.Object,
            StripeServiceMock.Object,
            NullLogger<BookingService>.Instance
        );
    }
}