using Movies.Domain.Models;

namespace Movies.Domain.Ports;

public interface IMovieSearchRequestsLogPort
{
    public Task AddAsync (MovieSearchRequestLogItem movieSearchRequestLogItem, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MovieSearchRequestLogItem>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<MovieSearchRequestLogItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MovieSearchRequestLogItem>> SearchByDatePeriodAsync(DateTimeOffset from, DateTimeOffset to, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MovieSearchDailyUsage>> GetMovieSearchDailyUsageAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken = default);
}
