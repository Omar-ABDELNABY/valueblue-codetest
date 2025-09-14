using AutoFixture.Xunit2;
using FluentAssertions;
using Moq;
using Movies.Application.Services;
using Movies.Domain.Exceptions;
using Movies.Domain.Models;
using Movies.Domain.Ports;

namespace Movies.Application.Tests.Unit.Services;

public class MovieSearchServiceTests
{
    private readonly Mock<IMovieSearchPort> _mockMovieSearchPort = new(MockBehavior.Strict);
    private readonly Mock<ISearchRequestLogService> _mockSearchRequestLogService = new(MockBehavior.Strict);
    private readonly MovieSearchService _sut;

    public MovieSearchServiceTests()
    {
        _sut = new MovieSearchService(
            new[] { _mockMovieSearchPort.Object },
            _mockSearchRequestLogService.Object);
    }

    [Theory, AutoData]
    public async Task SearchByToken_WhenProviderReturnsMovie_ReturnsDto_AndCallsSearchRequestLogService(MovieSearchResponse domainMovie)
    {
        // Arrange
        _mockMovieSearchPort
            .Setup(p => p.SearchByTokenAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(domainMovie);
        SetupSearchRequestLogService(domainMovie.Title, domainMovie.ImdbId);

        // Act
        var result = await _sut.SearchByTokenAsync(domainMovie.Title);

        // Assert
        result.Should().BeEquivalentTo(domainMovie);
        VerifySearchRequestLogServiceCalled(domainMovie.Title, domainMovie.ImdbId);
    }

    [Theory, AutoData]
    public async Task SearchByToken_WhenProviderThrowsNotFound_ThrowsMovieNotFoundException_AndCallsSearchRequestLogService(string searchToken, string exceptionMessage)
    {
        // Arrange
        _mockMovieSearchPort
            .Setup(p => p.SearchByTokenAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new MovieNotFoundException(exceptionMessage));
        SetupSearchRequestLogService(searchToken, null);

        // Act
        var action = async () => await _sut.SearchByTokenAsync(searchToken);

        // Assert
        var exception = await action.Should().ThrowExactlyAsync<MovieNotFoundException>();
        exception.Which.Message.Should().Contain(exceptionMessage);

        VerifySearchRequestLogServiceCalled(searchToken, null);
    }

    [Theory, AutoData]
    public async Task SearchByToken_WhenMultipleProviders_ReturnsFirstSuccessfulResult_AndCallsSearchRequestLogService(MovieSearchResponse domainMovie, string exceptionMessage)
    {
        // Arrange
        var mockProvider1 = new Mock<IMovieSearchPort>(MockBehavior.Strict);
        var mockProvider2 = new Mock<IMovieSearchPort>(MockBehavior.Strict);

        mockProvider1
            .Setup(p => p.SearchByTokenAsync(domainMovie.Title, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new MovieNotFoundException(exceptionMessage));

        mockProvider2
            .Setup(p => p.SearchByTokenAsync(domainMovie.Title, It.IsAny<CancellationToken>()))
            .ReturnsAsync(domainMovie);

        SetupSearchRequestLogService(domainMovie.Title, null);
        SetupSearchRequestLogService(domainMovie.Title, domainMovie.ImdbId);

        var sut = new MovieSearchService(new[] { mockProvider1.Object, mockProvider2.Object }, _mockSearchRequestLogService.Object);

        // Act
        var result = await sut.SearchByTokenAsync(domainMovie.Title);

        // Assert
        result.Should().BeEquivalentTo(domainMovie);

        VerifySearchRequestLogServiceCalled(domainMovie.Title, domainMovie.ImdbId);
    }

    [Theory, AutoData]
    public async Task SearchByToken_ThrowsException_WithAllProviderErrors_AndCallsSearchRequestLogService(string searchToken, string exceptionMessage1, string exceptionMessage2)
    {
        // Arrange
        var mockProvider1 = new Mock<IMovieSearchPort>(MockBehavior.Strict);
        var mockProvider2 = new Mock<IMovieSearchPort>(MockBehavior.Strict);

        mockProvider1
            .Setup(p => p.SearchByTokenAsync(searchToken, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new MovieNotFoundException(exceptionMessage1));

        mockProvider2
            .Setup(p => p.SearchByTokenAsync(searchToken, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new MovieNotFoundException(exceptionMessage2));

        SetupSearchRequestLogService(searchToken, null);

        var sut = new MovieSearchService(new[] { mockProvider1.Object, mockProvider2.Object }, _mockSearchRequestLogService.Object);

        // Act
        var action = async () => await sut.SearchByTokenAsync(searchToken);

        var exception = await action.Should().ThrowExactlyAsync<MovieNotFoundException>();
        exception.Which.Message.Should().Contain(exceptionMessage1);
        exception.Which.Message.Should().Contain(exceptionMessage2);

        VerifySearchRequestLogServiceCalled(searchToken, null);
    }

    private void SetupSearchRequestLogService(string searchToken, string? imdbId)
    {
        _mockSearchRequestLogService.Setup(s => s.LogRequestAsync(searchToken, imdbId, It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
    }

    private void VerifySearchRequestLogServiceCalled(string searchToken, string? imdbId) =>
        _mockSearchRequestLogService.Verify(s => s.LogRequestAsync(searchToken, imdbId, It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()), Times.Once);
}
