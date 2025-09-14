using Movies.Domain.Models;

namespace Movies.Domain.Ports;

public interface IMovieSearchPort
{
    public Task<MovieSearchResponse> SearchByTokenAsync(string searchToken, CancellationToken cancellationToken = default);
}
