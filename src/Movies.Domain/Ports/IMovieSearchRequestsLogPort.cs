using Movies.Domain.Models;

namespace Movies.Domain.Ports;

public interface IMovieSearchRequestsLogPort
{
    public Task AddAsync (MovieSearchRequestLogItem movieSearchRequestLogItem, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MovieSearchRequestLogItem>> GetAllAsync();
    Task<MovieSearchRequestLogItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
