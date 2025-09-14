using System.Diagnostics;
using Movies.Application.Ports;
using Movies.Common.Providers;
using Movies.Domain.Exceptions;
using Movies.Domain.Models;
using Movies.Domain.Ports;

namespace Movies.Application.Services;

public class MovieSearchService(
    IEnumerable<IMovieSearchPort> movieSearchProviders,
    IMovieSearchRequestsLogPort movieSearchRequestsLogPort,
    IClientInfoProvider clientInfoProvider,
    IDateTimeProvider dateTimeProvider) : IMovieSearchService
{
    public async Task<MovieSearchResponse> SearchByTokenAsync(string searchToken, CancellationToken cancellationToken = default)
    {
        var (movieSearchResponseDto, processingTime) = await SearchByTokenInternalAsync(searchToken, cancellationToken);

        return movieSearchResponseDto;
    }

    private async Task<(MovieSearchResponse, TimeSpan)> SearchByTokenInternalAsync(string searchToken, CancellationToken cancellationToken = default)
    {
        List<string> errors = new();
        var sw = Stopwatch.StartNew();
        MovieSearchResponse? movieSearchResponse = null;

        // For now we just have one provider
        foreach (var provider in movieSearchProviders)
        {
            try
            {
                movieSearchResponse = await provider.SearchByToken(searchToken, cancellationToken);
                return (movieSearchResponse, sw.Elapsed);
            }
            catch (MovieNotFoundException ex)
            {
                errors.Add($"Provider {provider.GetType().FullName}: {ex.Message}.");
            }
            finally
            {
                sw.Stop();
                await LogRequestAsync(searchToken, movieSearchResponse?.ImdbId, sw.Elapsed);
            }
        }

        throw new MovieNotFoundException($"No movie found for search token: {searchToken}. Errors: {string.Join(", ", errors)}");
    }

    private async Task LogRequestAsync(string searchToken, string? imdbId, TimeSpan processingTime)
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

        await movieSearchRequestsLogPort.AddAsync(movieSearchRequestLogItem);
    }
}
