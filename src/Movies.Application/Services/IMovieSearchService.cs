using Movies.Domain.Models;

namespace Movies.Application.Services;

public interface IMovieSearchService
{
    public Task<MovieSearchResponse> SearchByTokenAsync(string searchToken, CancellationToken cancellationToken = default);
}
