using Moq;
using Xunit;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using BookHotelApi.Services;
using BookHotelApi.Repository.Interface;
using BookHotelApi.Models;
using BookHotelApi.DTOs;
using System.ComponentModel.DataAnnotations;

namespace BookHotel.UnitTests;

public class ExtraService_UpdateExtraTests
{
    [Fact]
    public void UpdateExtra_Should_Update_Successfully()
    {
        // ARRANGE
        var repoMock = new Mock<IExtraRepo>();
        var cacheMock = new Mock<IMemoryCache>();

        var extra = new Extra
        {
            ExtraId = 1,
            ExtraName = "Old",
            ExtraDescription = "Old desc",
            ExtraPrice = 10
        };

        repoMock.Setup(r => r.GetExtraById(1)).Returns(extra);
        repoMock.Setup(r => r.IsSameNameExists(It.IsAny<string>(), 1)).Returns(false);

        var service = new ExtraService(repoMock.Object, cacheMock.Object, NullLogger<ExtraService>.Instance);

        var dto = new ExtraReceiveDto
        {
            ExtraName = "New",
            ExtraDescription = "New desc",
            ExtraPrice = 30
        };

        // ACT
        service.UpdateExtra(1, dto);

        // ASSERT
        repoMock.Verify(r => r.UpdateExtra(It.IsAny<Extra>()), Times.Once);
    }

    [Fact]
    public void UpdateExtra_Should_Throw_When_Not_Found()
    {
        // ARRANGE
        var repoMock = new Mock<IExtraRepo>();
        var cacheMock = new Mock<IMemoryCache>();

        repoMock.Setup(r => r.GetExtraById(It.IsAny<int>()))
                .Returns((Extra?)null);

        var service = new ExtraService(repoMock.Object, cacheMock.Object, NullLogger<ExtraService>.Instance);

        var dto = new ExtraReceiveDto
        {
            ExtraName = "Test",
            ExtraDescription = "desc",
            ExtraPrice = 10
        };

        // ACT
        var ex = Assert.Throws<InvalidOperationException>(() =>
            service.UpdateExtra(1, dto));

        // ASSERT
        Assert.NotNull(ex.InnerException);
        Assert.IsType<KeyNotFoundException>(ex.InnerException);
    }

    [Fact]
    public void UpdateExtra_Should_Throw_When_Name_Already_Exists()
    {
        // ARRANGE
        var repoMock = new Mock<IExtraRepo>();
        var cacheMock = new Mock<IMemoryCache>();

        var extra = new Extra { ExtraId = 1 };

        repoMock.Setup(r => r.GetExtraById(1)).Returns(extra);
        repoMock.Setup(r => r.IsSameNameExists(It.IsAny<string>(), 1)).Returns(true);

        var service = new ExtraService(repoMock.Object, cacheMock.Object, NullLogger<ExtraService>.Instance);

        var dto = new ExtraReceiveDto
        {
            ExtraName = "Duplicate",
            ExtraDescription = "desc",
            ExtraPrice = 10
        };

        // ACT
        var ex = Assert.Throws<InvalidOperationException>(() =>
            service.UpdateExtra(1, dto));

        // ASSERT
        Assert.IsType<ValidationException>(ex.InnerException);
    }
}