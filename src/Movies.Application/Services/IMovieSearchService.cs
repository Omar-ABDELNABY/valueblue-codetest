using Movies.Application.Models;

namespace Movies.Application.Services;

public interface IMovieSearchService
{
    public Task<MovieSearchResponseDto> SearchByTokenAsync(string searchToken, CancellationToken cancellationToken = default);
}
