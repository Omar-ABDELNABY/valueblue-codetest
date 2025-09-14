using System.Diagnostics;
using Movies.Domain.Exceptions;
using Movies.Domain.Models;
using Movies.Domain.Ports;

namespace Movies.Application.Services;

internal class MovieSearchService(
    IEnumerable<IMovieSearchPort> movieSearchPorts,
    ISearchRequestLogService searchRequestLogService) : IMovieSearchService
{
    public async Task<MovieSearchResponse> SearchByTokenAsync(string searchToken, CancellationToken cancellationToken = default)
    {
        var (movieSearchResponse, processingTime, errors) = await SearchByTokenInternalAsync(searchToken, cancellationToken);

        await searchRequestLogService.LogRequestAsync(searchToken, movieSearchResponse?.ImdbId, processingTime, cancellationToken);

        return movieSearchResponse ??
            throw new MovieNotFoundException($"No movie found for search token: {searchToken}. Errors: {string.Join(", ", errors)}");
    }

    private async Task<(MovieSearchResponse? Response, TimeSpan ProcessingTime, List<string> Errors)> SearchByTokenInternalAsync(string searchToken, CancellationToken cancellationToken = default)
    {
        List<string> errors = new();
        var sw = Stopwatch.StartNew();
        MovieSearchResponse? movieSearchResponse = null;

        // For now we just have one MovieSearchPort/provider
        foreach (var movieSearchPort in movieSearchPorts)
        {

            try
            {
                movieSearchResponse = await movieSearchPort.SearchByTokenAsync(searchToken, cancellationToken);
            }
            catch (MovieNotFoundException ex)
            {
                errors.Add($"Provider {movieSearchPort.GetType().FullName}: {ex.Message}.");
            }
        }
        sw.Stop();
        return (movieSearchResponse, sw.Elapsed, errors);
    }
}
