using Moq;
using Xunit;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using BookHotelApi.Services;
using BookHotelApi.Repository.Interface;
using BookHotelApi.Models;
using System.ComponentModel.DataAnnotations;

namespace BookHotel.UnitTests;

public class ExtraService_AddExtraTests
{
    [Fact]
    public void AddExtra_Should_Add_Extra_When_Valid()
    {
        // ARRANGE
        var repoMock = new Mock<IExtraRepo>();
        var cacheMock = new Mock<IMemoryCache>();

        repoMock.Setup(r => r.IsSameNameExists(It.IsAny<string>(), null))
                .Returns(false);

        var service = new ExtraService(repoMock.Object, cacheMock.Object, NullLogger<ExtraService>.Instance);

        var extra = new Extra
        {
            ExtraName = "Spa",
            ExtraDescription = "desc",
            ExtraPrice = 20
        };

        // ACT
        service.AddExtra(extra);

        // ASSERT
        repoMock.Verify(r => r.AddExtra(extra), Times.Once);
    }

    [Fact]
    public void AddExtra_Should_Throw_When_Name_Already_Exists()
    {
        // ARRANGE
        var repoMock = new Mock<IExtraRepo>();
        var cacheMock = new Mock<IMemoryCache>();

        repoMock.Setup(r => r.IsSameNameExists(It.IsAny<string>(), null))
                .Returns(true);

        var service = new ExtraService(repoMock.Object, cacheMock.Object, NullLogger<ExtraService>.Instance);

        var extra = new Extra
        {
            ExtraName = "Spa",
            ExtraDescription = "desc",
            ExtraPrice = 20
        };

        // ACT
        var ex = Assert.Throws<InvalidOperationException>(() =>
            service.AddExtra(extra));

        // ASSERT
        Assert.NotNull(ex.InnerException);
        Assert.IsType<ValidationException>(ex.InnerException);
    }
}