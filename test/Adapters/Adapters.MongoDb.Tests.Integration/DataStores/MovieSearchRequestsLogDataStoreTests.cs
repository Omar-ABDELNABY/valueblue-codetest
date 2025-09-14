using Adapters.MongoDb.Tests.Integration.Extensions;
using AutoFixture.Xunit2;
using FluentAssertions;
using Movies.Domain.Models;
using Movies.Domain.Ports;

namespace Adapters.MongoDb.Tests.Integration.DataStores;

public class MovieSearchRequestsLogDataStoreTests : TestBase
{
    // TODO: Rename
    [Theory, AutoData]
    public async Task AddAsync_Adds(MovieSearchRequestLogItem movieSearchRequestLogItem, uint timestampInMilliseconds)
    {
        // Arrange
        movieSearchRequestLogItem = movieSearchRequestLogItem with
        {
            ProcessingTime = TimeSpan.FromMilliseconds(timestampInMilliseconds)
        };

        var sut = GetService<IMovieSearchRequestsLogPort>();

        // Act
        await sut.AddAsync(movieSearchRequestLogItem);

        // Assert
        var savedItem = await sut.GetByIdAsync(movieSearchRequestLogItem.Id);

        movieSearchRequestLogItem.Should().BeEquivalentTo(savedItem, options => options.ApproximateUtcDateTimeOffsetAssertion());
    }

    [Theory, AutoData]
    public async Task GetAllAsync_Returns_AllAddedItems(MovieSearchRequestLogItem item1, MovieSearchRequestLogItem item2, uint timestampInMilliseconds)
    {
        // Arrange
        item1 = item1 with
        {
            ProcessingTime = TimeSpan.FromMilliseconds(timestampInMilliseconds)
        };

        item2 = item2 with
        {
            ProcessingTime = TimeSpan.FromMilliseconds(timestampInMilliseconds)
        };

        var sut = GetService<IMovieSearchRequestsLogPort>();

        // Act
        await sut.AddAsync(item1);
        await sut.AddAsync(item2);

        // Assert
        var allItems = await sut.GetAllAsync();

        allItems.Should().ContainEquivalentOf(item1, options => options.ApproximateUtcDateTimeOffsetAssertion());
        allItems.Should().ContainEquivalentOf(item2, options => options.ApproximateUtcDateTimeOffsetAssertion());
    }

    [Theory, AutoData]
    public async Task DeleteAsync_Removes_Item(MovieSearchRequestLogItem movieSearchRequestLogItem)
    {
        // Arrange
        var sut = GetService<IMovieSearchRequestsLogPort>();

        await sut.AddAsync(movieSearchRequestLogItem);

        // Act
        await sut.DeleteAsync(movieSearchRequestLogItem.Id);

        // Assert
        var deletedItem = await sut.GetByIdAsync(movieSearchRequestLogItem.Id);
        deletedItem.Should().BeNull();
    }

    [Theory, AutoData]
    public async Task SearchByDatePeriodAsync_Returns_ItemsWithinPeriod(
        MovieSearchRequestLogItem item1,
        MovieSearchRequestLogItem item2,
        MovieSearchRequestLogItem item3,
        uint timestampInMilliseconds)
    {
        // Arrange
        var sut = GetService<IMovieSearchRequestsLogPort>();

        item1 = item1 with { TimeStamp = DateTimeOffset.UtcNow.AddDays(-2), ProcessingTime = TimeSpan.FromMilliseconds(timestampInMilliseconds) };
        item2 = item2 with { TimeStamp = DateTimeOffset.UtcNow.AddDays(-1), ProcessingTime = TimeSpan.FromMilliseconds(timestampInMilliseconds) };
        item3 = item3 with { TimeStamp = DateTimeOffset.UtcNow.AddDays(-5), ProcessingTime = TimeSpan.FromMilliseconds(timestampInMilliseconds) };

        await sut.AddAsync(item1);
        await sut.AddAsync(item2);
        await sut.AddAsync(item3);

        var from = DateTimeOffset.UtcNow.AddDays(-3);
        var to = DateTimeOffset.UtcNow;

        // Act
        var results = await sut.SearchByDatePeriodAsync(from, to);

        // Assert
        results.Should().ContainEquivalentOf(item1, options => options.ApproximateUtcDateTimeOffsetAssertion());
        results.Should().ContainEquivalentOf(item2, options => options.ApproximateUtcDateTimeOffsetAssertion());

        results.Should().NotContainEquivalentOf(item3);
    }

    [Theory, AutoData]
    public async Task GetMovieSearchDailyUsageAsync_Returns_CorrectCounts(
        MovieSearchRequestLogItem item1Day1,
        MovieSearchRequestLogItem item2Day1,
        MovieSearchRequestLogItem itemDay2,
        MovieSearchRequestLogItem itemOutsideWindow,
        DateTime dateInsideWindow,
        DateTime dateOutsideWindow,
        uint timestampInMilliseconds)
    {
        // Arrange
        var day1 = DateOnly.FromDateTime(dateInsideWindow);
        var day2 = day1.AddDays(1);

        var sut = GetService<IMovieSearchRequestsLogPort>();

        var day1Start = new DateTimeOffset(dateInsideWindow.Year, dateInsideWindow.Month, dateInsideWindow.Day, 0, 0, 0, TimeSpan.Zero);
        var day1End = day1Start.AddDays(1).AddTicks(-1);
        var day2Start = day1Start.AddDays(1);
        var dayOutsideWindow = new DateTimeOffset(dateOutsideWindow.Year, dateOutsideWindow.Month, dateOutsideWindow.Day, 0, 0, 0, TimeSpan.Zero);

        item1Day1 = item1Day1 with { TimeStamp = day1Start, ProcessingTime = TimeSpan.FromMilliseconds(timestampInMilliseconds) };
        item2Day1 = item2Day1 with { TimeStamp = day1End, ProcessingTime = TimeSpan.FromMilliseconds(timestampInMilliseconds) };
        itemDay2 = itemDay2 with { TimeStamp = day2Start, ProcessingTime = TimeSpan.FromMilliseconds(timestampInMilliseconds) };
        itemOutsideWindow = itemOutsideWindow with { TimeStamp = dayOutsideWindow, ProcessingTime = TimeSpan.FromMilliseconds(timestampInMilliseconds) };

        await sut.AddAsync(item1Day1);
        await sut.AddAsync(item2Day1);
        await sut.AddAsync(itemDay2);
        await sut.AddAsync(itemOutsideWindow);

        // Act
        var results = await sut.GetMovieSearchDailyUsageAsync(
            DateOnly.FromDateTime(dateInsideWindow),
            DateOnly.FromDateTime(dateInsideWindow.AddDays(1)));

        // Assert
        results.Should().HaveCount(2);
        results[0].Date.Should().Be(day1);
        results[0].Count.Should().Be(2);
        results[1].Date.Should().Be(day2);
        results[1].Count.Should().Be(1);
    }
}
