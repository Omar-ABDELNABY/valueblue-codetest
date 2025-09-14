using Movies.Application.Ports;
using Movies.Common.Providers;
using Movies.Domain.Models;
using Movies.Domain.Ports;

namespace Movies.Application.Services;

internal class SearchRequestLogService(
    IMovieSearchRequestsLogPort movieSearchRequestsLogPort,
    IClientInfoProvider clientInfoProvider,
    IDateTimeProvider dateTimeProvider) : ISearchRequestLogService
{
    public async Task LogRequestAsync(string searchToken, string? imdbId, TimeSpan processingTime, CancellationToken cancellationToken = default)
    {
        var currentDateTime = dateTimeProvider.UtcNow;

        var ipAddress = clientInfoProvider.GetClientIp();

        var movieSearchRequestLogItem = new MovieSearchRequestLogItem()
        {
            Id = Guid.NewGuid(),
            SearchToken = searchToken,
            ImdbId = imdbId,
            ProcessingTime = processingTime,
            TimeStamp = currentDateTime,
            IpAddress = ipAddress
        };

        await movieSearchRequestsLogPort.AddAsync(movieSearchRequestLogItem, cancellationToken);
    }
}
