using MoviesApi.Models;

namespace MoviesApi.Services;

public interface IMovieSearchService
{
    public Task<MovieSearchResponseDto> SearchByToken(string searchToken, CancellationToken cancellationToken = default);
}
