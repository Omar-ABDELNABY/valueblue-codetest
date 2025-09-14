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

        movieSearchRequestLogItem.Should().BeEquivalentTo(savedItem, options => options
            .Using<DateTimeOffset>(ctx => ctx.Subject.ToUniversalTime()
                .Should().BeCloseTo(ctx.Expectation.ToUniversalTime(), TimeSpan.FromMilliseconds(1)))
            .WhenTypeIs<DateTimeOffset>());
    }
}
