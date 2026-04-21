using Microsoft.EntityFrameworkCore;
using BookHotelApi.Data;
using BookHotelApi.DTOs;
using System.Net.Http.Json;
using System.Net;
using BookHotel.IntegrationTests.Helpers;

namespace BookHotel.IntegrationTests;

public class ExtraTests : IAsyncLifetime
{
    private TestDbFixture _fixture = new();
    private HttpClient _client = null!;
    private BookHotelApiContext _context_api = null!;

    public async Task InitializeAsync()
    {
        await _fixture.InitializeAsync();
        _context_api = _fixture.Context;
        _client = TestClientHelper.CreateTestClient(_fixture.Context);
    }

    public async Task DisposeAsync()
    {
        await _fixture.DisposeAsync();
        _client.Dispose();
    }

    [Fact]
    public async void TestReadExtras()
    {
        // Initialisation
        var extra1 = DefaultHelper.CreateExtra(_context_api, "Extra 1");
        var extra2 = DefaultHelper.CreateExtra(_context_api, "Extra 2");

        // Action
        var response = await _client.GetAsync("/extra");

        // Tests
        var extras = await response.Content.ReadFromJsonAsync<List<ExtraDto>>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(extras);
        Assert.IsType<List<ExtraDto>>(extras);
        Assert.Equal(extra1.ExtraName, extras[0].ExtraName);
        Assert.Equal(extra2.ExtraName, extras[1].ExtraName);

    }

    [Fact]
    public async void TestAddExtra()
    {
        // Initialisation
        ExtraReceiveDto extraNew = new ExtraReceiveDto
        {
            ExtraName = "Petit déjeuner",
            ExtraDescription = "Buffet continental avec viennoiseries."
        };

        // Action
        var response = await _client.PostAsJsonAsync("/extra", extraNew);

        // Test
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var extras = _context_api.Extras.AsNoTracking().ToList();
        Assert.Single(extras);
        Assert.Equal(extraNew.ExtraName, extras[0].ExtraName);
        Assert.Equal(extraNew.ExtraDescription, extras[0].ExtraDescription);
    }

    [Fact]
    public async void TestUpdateExtra()
    {
        // Initialisation
        var extra = DefaultHelper.CreateExtra(_context_api);

        ExtraReceiveDto extraUpdate = new ExtraReceiveDto
        {
            ExtraName = "Extra Update",
            ExtraDescription = "Buffet continental avec œufs et bacon"
        };

        // Action
        var response = await _client.PutAsJsonAsync($"/extra/{extra.ExtraId}", extraUpdate);

        // Tests
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var extraUpdated = await _context_api.Extras.AsNoTracking().FirstOrDefaultAsync(e => e.ExtraId == extra.ExtraId);
        Assert.NotNull(extraUpdated);
        Assert.Equal(extraUpdate.ExtraName, extraUpdated.ExtraName);
        Assert.Equal(extraUpdate.ExtraDescription, extraUpdated.ExtraDescription);
    }

    [Fact]
    public async void TestUpdateExtras()
    {
        // Initialisation
        var extra1 = DefaultHelper.CreateExtra(_context_api, "Petit déjeuner");
        var extra2 = DefaultHelper.CreateExtra(_context_api, "Parking");

        var extrasUpdate = new List<ExtraBatchUpdateDto>
        {
            new ExtraBatchUpdateDto
            {
                ExtraId = extra1.ExtraId,
                ExtraName = "Petit déjeuner complet",
                ExtraDescription = "Buffet continental avec œufs"
            },
            new ExtraBatchUpdateDto
            {
                ExtraId = extra2.ExtraId,
                ExtraName = "Parking sécurisé",
                ExtraDescription = "Place de parking privée et sécurisée"
            }
        };

        // Action
        var response = await _client.PutAsJsonAsync($"/extra", extrasUpdate);

        // Tests
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var updatedExtras = _context_api.Extras.AsNoTracking().ToList();
        
        Assert.Equal(2, updatedExtras.Count);

        Assert.Equal(extrasUpdate[0].ExtraName, updatedExtras[0].ExtraName);
        Assert.Equal(extrasUpdate[0].ExtraDescription, updatedExtras[0].ExtraDescription);

        Assert.Equal(extrasUpdate[1].ExtraName, updatedExtras[1].ExtraName);
        Assert.Equal(extrasUpdate[1].ExtraDescription, updatedExtras[1].ExtraDescription);
    }

    [Fact]
    public async void TestDeleteExtra()
    {
        // Initialisation
        var extra = DefaultHelper.CreateExtra(_context_api);

        // Action
        var response = await _client.DeleteAsync($"/extra/{extra.ExtraId}");

        // Tests
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var extrasEmpty = await _context_api.Extras.AsNoTracking().ToListAsync();
        Assert.Empty(extrasEmpty);
    }

}
