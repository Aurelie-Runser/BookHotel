using Microsoft.EntityFrameworkCore;
using BookHotelApi.Data;
using BookHotelApi.DTOs;
using System.Net.Http.Json;
using System.Net;
using System.Text.Json;
using BookHotel.IntegrationTests.Helpers;

namespace BookHotel.IntegrationTests;

public class RoomTestsError : IAsyncLifetime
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
    public async void TestReadRoomsNull()
    {
        // Initialisation

        // Action
        var response = await _client.GetAsync("/room");

        // Tests
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

}
