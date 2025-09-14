namespace Movies.Domain.Models;

public record MovieSearchRequestLogItem
{
    public required Guid Id { get; init; } = Guid.NewGuid();
    public required string SearchToken { get; init; }
    public string? ImdbId { get; init; }
    public required TimeSpan ProcessingTime { get; init; }
    public required DateTimeOffset TimeStamp { get; init; }
    public string? IpAddress { get; init; }
}
