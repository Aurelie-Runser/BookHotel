using Moq;
using Xunit;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using BookHotelApi.Services;
using BookHotelApi.Repository.Interface;
using BookHotelApi.Models;
using BookHotelApi.DTOs;

namespace BookHotel.UnitTests;

public class ExtraService_UpdateExtrasTests
{
    [Fact]
    public void UpdateExtras_Should_Update_All()
    {
        // ARRANGE
        var repoMock = new Mock<IExtraRepo>();
        var cacheMock = new Mock<IMemoryCache>();

        var extras = new List<Extra>
        {
            new Extra { ExtraId = 1, ExtraName = "A", ExtraDescription = "a", ExtraPrice = 10 }
        };

        repoMock.Setup(r => r.GetExtras()).Returns(extras);

        var service = new ExtraService(repoMock.Object, cacheMock.Object, NullLogger<ExtraService>.Instance);

        var dtos = new List<ExtraBatchUpdateDto>
        {
            new ExtraBatchUpdateDto
            {
                ExtraId = 1,
                ExtraName = "B",
                ExtraDescription = "b",
                ExtraPrice = 20
            }
        };

        // ACT
        service.UpdateExtras(dtos);

        // ASSERT
        repoMock.Verify(r => r.UpdateExtras(It.IsAny<List<Extra>>()), Times.Once);
    }

    [Fact]
    public void UpdateExtras_Should_Throw_When_No_Extras()
    {
        // ARRANGE
        var repoMock = new Mock<IExtraRepo>();
        var cacheMock = new Mock<IMemoryCache>();

        repoMock.Setup(r => r.GetExtras()).Returns((List<Extra>?)null);

        var service = new ExtraService(repoMock.Object, cacheMock.Object, NullLogger<ExtraService>.Instance);

        var dtos = new List<ExtraBatchUpdateDto>();

        // ACT + ASSERT
        Assert.Throws<KeyNotFoundException>(() =>
            service.UpdateExtras(dtos));
    }
}