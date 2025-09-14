using System.Text.Json;
using AutoFixture;
using AutoFixture.Xunit2;
using FluentAssertions;
using Moq;
using Movies.Domain.Models;
using MoviesApi.Models;

namespace Movies.Api.Tests.Integration.Controllers;

public class SearchRequestLogControllerTests(CustomWebApplicationFactory factory) : IntegrationTestBase(factory)
{
    private readonly Fixture _fixture = new();

    [Fact]
    public async Task WhenGettingAllMovieSearchRequestsLogs_ReturnsExpectedResult()
    {
        // Arrange
        var movieSearchRequestLogItems = GetMovieSearchRequestLogItems();

        var endpoint = $"/admin/search-request-log/get-all";

        var request = new HttpRequestMessage(HttpMethod.Get, endpoint);

        Factory.MockMovieSearchRequestsLogPort.Setup(s =>
                s.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(movieSearchRequestLogItems);

        // Act
        var result = await GetHttpClient().SendAsync(request);

        // Assert
        result.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        result.Content.Should().NotBeNull();
        var response = await result.Content.ReadAsStringAsync();
        var responseMovieSearchRequestLogItemsDto = JsonSerializer.Deserialize<List<MovieSearchRequestLogItemDto>>(response,
            new JsonSerializerOptions() { PropertyNameCaseInsensitive = true });

        responseMovieSearchRequestLogItemsDto.Should().BeEquivalentTo(movieSearchRequestLogItems.Select(MovieSearchRequestLogItemDto.FromDomainModel));
    }

    [Fact]
    public async Task GivenValidId_WhenGettingMovieSearchRequestsLogById_ReturnsExpectedResult()
    {
        // Arrange
        var movieSearchRequestLogItem = GetMovieSearchRequestLogItem();

        var endpoint = $"/admin/search-request-log/{movieSearchRequestLogItem.Id}";

        var request = new HttpRequestMessage(HttpMethod.Get, endpoint);

        Factory.MockMovieSearchRequestsLogPort.Setup(s =>
                s.GetByIdAsync(movieSearchRequestLogItem.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(movieSearchRequestLogItem);

        // Act
        var result = await GetHttpClient().SendAsync(request);

        // Assert
        result.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        result.Content.Should().NotBeNull();
        var response = await result.Content.ReadAsStringAsync();
        var responseMovieSearchRequestLogItemDto = JsonSerializer.Deserialize<MovieSearchRequestLogItemDto>(response,
            new JsonSerializerOptions() { PropertyNameCaseInsensitive = true });

        responseMovieSearchRequestLogItemDto.Should().BeEquivalentTo(MovieSearchRequestLogItemDto.FromDomainModel(movieSearchRequestLogItem));
    }

    [Theory, AutoData]
    public async Task GivenFromAndToDates_WhenGettingMovieSearchRequestsLogByDatePeriod_ReturnsExpectedResult(DateTimeOffset from, DateTimeOffset to)
    {
        // Arrange
        var movieSearchRequestLogItems = GetMovieSearchRequestLogItems();

        var endpoint = $"/admin/search-request-log/get-by-date-period?from={from:yyyy-MM-ddTHH:mm:ss}&to={to:yyyy-MM-ddTHH:mm:ss}";

        var request = new HttpRequestMessage(HttpMethod.Get, endpoint);

        Factory.MockMovieSearchRequestsLogPort.Setup(s =>
                s.SearchByDatePeriodAsync(
                    It.Is<DateTimeOffset>(x => CloseTo(x, from, 1)),
                    It.Is<DateTimeOffset>(x => CloseTo(x, to, 1)),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(movieSearchRequestLogItems);

        // Act
        var result = await GetHttpClient().SendAsync(request);

        // Assert
        result.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        result.Content.Should().NotBeNull();
        var response = await result.Content.ReadAsStringAsync();
        var responseMovieSearchRequestLogItemsDto = JsonSerializer.Deserialize<List<MovieSearchRequestLogItemDto>>(response,
            new JsonSerializerOptions() { PropertyNameCaseInsensitive = true });

        responseMovieSearchRequestLogItemsDto.Should().BeEquivalentTo(movieSearchRequestLogItems.Select(MovieSearchRequestLogItemDto.FromDomainModel));
    }

    [Fact]
    public async Task WhenGettingUsagePerDay_ReturnsExpectedResult()
    {
        // Arrange
        var dailyUsage = new List<MovieSearchDailyUsage>
        {
            new MovieSearchDailyUsage()
            {
                Date = DateOnly.FromDateTime(DateTime.Now),
                Count = 10
            },
            new MovieSearchDailyUsage()
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(1)),
                Count = 11
            }
        };

        var endpoint = $"/admin/search-request-log/usage-per-day";

        var request = new HttpRequestMessage(HttpMethod.Get, endpoint);

        Factory.MockMovieSearchRequestsLogPort.Setup(s =>
                s.GetMovieSearchDailyUsageAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(dailyUsage);

        // Act
        var result = await GetHttpClient().SendAsync(request);

        // Assert
        result.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        result.Content.Should().NotBeNull();
        var response = await result.Content.ReadAsStringAsync();
        var responseMovieSearchDailyUsagesDto = JsonSerializer.Deserialize<List<MovieSearchDailyUsageDto>>(response,
            new JsonSerializerOptions() { PropertyNameCaseInsensitive = true });

        responseMovieSearchDailyUsagesDto.Should().BeEquivalentTo(dailyUsage.Select(MovieSearchDailyUsageDto.FromDomainModel));
    }

    [Theory, AutoData]
    public async Task GivenValidId_WhenDeletingMovieSearchRequestsLogById_ReturnsSuccess(Guid id)
    {
        // Arrange
        var endpoint = $"/admin/search-request-log/{id}";

        var request = new HttpRequestMessage(HttpMethod.Delete, endpoint);

        Factory.MockMovieSearchRequestsLogPort.Setup(s =>
                s.DeleteAsync(id, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await GetHttpClient().SendAsync(request);

        // Assert
        result.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
    }

    private List<MovieSearchRequestLogItem> GetMovieSearchRequestLogItems()
    {
        var items = _fixture.CreateMany<MovieSearchRequestLogItem>().ToList();
        var processingTimeInMs = _fixture.Create<uint>();
        items = items.Select(item => item with
        {
            ProcessingTime = TimeSpan.FromMilliseconds(processingTimeInMs)
        }).ToList();
        return items;
    }

    private MovieSearchRequestLogItem GetMovieSearchRequestLogItem()
    {
        var item = _fixture.Create<MovieSearchRequestLogItem>();
        var processingTimeInMs = _fixture.Create<uint>();
        item = item with
        {
            ProcessingTime = TimeSpan.FromMilliseconds(processingTimeInMs)
        };
        return item;
    }

    private static bool CloseTo(DateTimeOffset actual, DateTimeOffset expected, int seconds = 1) =>
        Math.Abs((actual - expected).TotalSeconds) <= seconds;
}
