using FluentAssertions;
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
        response.Should().NotBeNull();
        response.Title.Should().Be("Face Off");
        response.ImdbId.Should().Be("tt1663641");
    }
}
