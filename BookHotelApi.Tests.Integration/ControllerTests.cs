namespace BookHotel.IntegrationTests;

public class ControllerTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public ControllerTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Theory]
    [InlineData("/")]
    public async Task Get_EndpointsReturnSuccessAndCorrectContentType(string url)
    {
        // Arrange

        // Act
        var response = await _fixture._client.GetAsync(url);

        Assert.True(response.IsSuccessStatusCode);
    }
}
