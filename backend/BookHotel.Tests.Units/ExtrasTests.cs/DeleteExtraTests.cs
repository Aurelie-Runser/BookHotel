using Moq;
using Xunit;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using BookHotelApi.Services;
using BookHotelApi.Repository.Interface;
using BookHotelApi.Models;

namespace BookHotel.UnitTests;

public class ExtraService_DeleteExtraTests
{
    [Fact]
    public void DeleteExtra_Should_Call_Delete()
    {
        // ARRANGE
        var repoMock = new Mock<IExtraRepo>();
        var cacheMock = new Mock<IMemoryCache>();

        var extra = new Extra { ExtraId = 1 };

        repoMock.Setup(r => r.GetExtraById(1)).Returns(extra);

        var service = new ExtraService(repoMock.Object, cacheMock.Object, NullLogger<ExtraService>.Instance);

        // ACT
        service.DeleteExtra(1);

        // ASSERT
        repoMock.Verify(r => r.DeleteExtra(extra), Times.Once);
    }

    [Fact]
    public void DeleteExtra_Should_Throw_When_Not_Found()
    {
        // ARRANGE
        var repoMock = new Mock<IExtraRepo>();
        var cacheMock = new Mock<IMemoryCache>();

        repoMock.Setup(r => r.GetExtraById(It.IsAny<int>()))
                .Returns((Extra?)null);

        var service = new ExtraService(repoMock.Object, cacheMock.Object, NullLogger<ExtraService>.Instance);

        // ACT
        var ex = Assert.Throws<KeyNotFoundException>(() =>
            service.DeleteExtra(1));

        // ASSERT
        Assert.Equal("L'extra n'existe pas.", ex.Message);
    }
}