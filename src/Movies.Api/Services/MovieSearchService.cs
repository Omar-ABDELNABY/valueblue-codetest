using Movies.Domain.Exceptions;
using Movies.Domain.Ports;
using MoviesApi.Models;

namespace MoviesApi.Services;

public class MovieSearchService : IMovieSearchService
{
    private readonly IEnumerable<IMovieSearchPort> _movieSearchProviders;

    public MovieSearchService(IEnumerable<IMovieSearchPort> movieSearchProviders)
    {
        _movieSearchProviders = movieSearchProviders;
    }

    public async Task<MovieSearchResponseDto> SearchByToken(string searchToken, CancellationToken cancellationToken = default)
    {
        List<string> errors = new();

        // For now we just have one provider
        foreach (var provider in _movieSearchProviders)
        {
            try
            {
                var result = await provider.SearchByToken(searchToken, cancellationToken);
                return MovieSearchResponseDto.FromDomainModel(result);
            }
            catch (MovieNotFoundException ex)
            {
                errors.Add($"Provider {provider.GetType().FullName}: {ex.Message}.");
            }
        }

        throw new MovieNotFoundException($"No movie found for search token: {searchToken}. Errors: {string.Join(", ", errors)}");
    }
}
