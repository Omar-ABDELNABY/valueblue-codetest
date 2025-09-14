namespace Movies.Application.Services;

public interface ISearchRequestLogService
{
    Task LogRequestAsync(string searchToken, string? imdbId, TimeSpan processingTime, CancellationToken cancellationToken = default);
}
