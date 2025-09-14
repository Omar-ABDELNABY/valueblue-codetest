using AutoFixture.Xunit2;
using Moq;
using Movies.Application.Ports;
using Movies.Application.Services;
using Movies.Common.Providers;
using Movies.Domain.Models;
using Movies.Domain.Ports;

namespace Movies.Application.Tests.Unit.Services;

public class SearchRequestLogServiceTests
{
    private readonly Mock<IMovieSearchRequestsLogPort> _mockMovieSearchRequestsLogPort = new(MockBehavior.Strict);
    private readonly Mock<IClientInfoProvider> _mockClientInfoProvider = new(MockBehavior.Strict);
    private readonly Mock<IDateTimeProvider> _mockDateTimeProvider = new(MockBehavior.Strict);
    private readonly SearchRequestLogService _sut;

    public SearchRequestLogServiceTests()
    {
        _sut = new SearchRequestLogService(
            _mockMovieSearchRequestsLogPort.Object,
            _mockClientInfoProvider.Object,
            _mockDateTimeProvider.Object);
    }

    [Theory, AutoData]
    public async Task GivenValidInput_WhenLogRequestAsync_CallsMovieSearchRequestsLogPortAddAsync(string searchToken, string? imdbId, TimeSpan processingTime, DateTimeOffset currentDateTime, string ipAddress)
    {
        // Arrange
        _mockDateTimeProvider
            .Setup(p => p.UtcNow)
            .Returns(currentDateTime);

        _mockClientInfoProvider
            .Setup(p => p.GetClientIp())
            .Returns(ipAddress);

        _mockMovieSearchRequestsLogPort
            .Setup(p => p.AddAsync(It.Is<MovieSearchRequestLogItem>(item =>
                item.SearchToken == searchToken &&
                item.ImdbId == imdbId &&
                item.ProcessingTime == processingTime &&
                item.TimeStamp == currentDateTime &&
                item.IpAddress == ipAddress), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _sut.LogRequestAsync(searchToken, imdbId, processingTime);

        // Assert
        _mockDateTimeProvider.VerifyAll();
        _mockClientInfoProvider.VerifyAll();
        _mockMovieSearchRequestsLogPort.VerifyAll();
    }
}
