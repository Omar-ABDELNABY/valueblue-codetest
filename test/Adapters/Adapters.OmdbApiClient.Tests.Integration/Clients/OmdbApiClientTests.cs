using Movies.Domain.Ports;

namespace Adapters.OmdbApiClient.Tests.Integration.Clients;

public class OmdbApiClientTests : TestBase
{
    [Fact]
    public async Task GivenValidSearchQuery_WhenGetListings_ThenReturnsListingsResponse()
    {
        // Arrange
        var searchToken = "Face off";

        var sut = GetService<IMovieSearchPort>();

        // Act
        var response = await sut.SearchByTokenAsync(searchToken);

        // Assert
        Assert.NotNull(response);
        Assert.Equal("Face Off", response.Title);
        Assert.Equal("tt1663641", response.ImdbId);
    }
}
