using Movies.Domain.Models;

namespace Movies.Domain.Ports;

public interface IMovieSearchPort
{
    public Task<MovieSearchResponse> SearchByToken(string searchToken, CancellationToken cancellationToken = default);
}
