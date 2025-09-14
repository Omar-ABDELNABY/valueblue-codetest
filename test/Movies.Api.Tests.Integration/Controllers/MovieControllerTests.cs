using System.Text.Json;
using AutoFixture.Xunit2;
using FluentAssertions;
using Moq;
using Movies.Domain.Models;
using MoviesApi.Models;

namespace Movies.Api.Tests.Integration.Controllers;

public class MovieControllerTests(CustomWebApplicationFactory factory) : IntegrationTestBase(factory)
{
    [Theory, AutoData]
    public async Task GivenValidSearchToken_WhenSearchingForMovie_ReturnsExpectedResult(MovieSearchResponse movieSearchResponse)
    {
        // Arrange
        var endpoint = $"movies/search?searchToken={movieSearchResponse.Title}";

        var request = new HttpRequestMessage(HttpMethod.Get, endpoint);

        Factory.MockMovieSearchService.Setup(s =>
                s.SearchByTokenAsync(movieSearchResponse.Title, It.IsAny<CancellationToken>()))
            .ReturnsAsync(movieSearchResponse);

        // Act
        var result = await GetHttpClient(isAuthenticated: false).SendAsync(request);

        // Assert
        result.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        result.Content.Should().NotBeNull();
        var response = await result.Content.ReadAsStringAsync();
        var responseMovieSearchResponseDto = JsonSerializer.Deserialize<MovieSearchResponseDto>(response,
            new JsonSerializerOptions() { PropertyNameCaseInsensitive = true });

        responseMovieSearchResponseDto.Should().BeEquivalentTo(movieSearchResponse);
    }
}
