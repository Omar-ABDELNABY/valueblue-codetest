using Microsoft.Extensions.Caching.Memory;
using Movies.Domain.Models;
using Movies.Domain.Ports;

namespace Adapters.OmdbApiClient.Clients;

public class CachedOmdbApiClient(IMovieSearchPort innerMovieSearchPort, IMemoryCache cache) : IMovieSearchPort
{
    private const uint CachingTimeInMinutes = 5;

    public async Task<MovieSearchResponse> SearchByTokenAsync(string searchToken, CancellationToken cancellationToken = default)
    {
        if (cache.TryGetValue(searchToken, out MovieSearchResponse? cachedMovieSearchResponse))
        {
            return cachedMovieSearchResponse!;
        }

        var movieSearchResponse = await innerMovieSearchPort.SearchByTokenAsync(searchToken, cancellationToken);

        cache.Set(searchToken, movieSearchResponse, TimeSpan.FromMinutes(CachingTimeInMinutes));

        return movieSearchResponse;
    }
}
