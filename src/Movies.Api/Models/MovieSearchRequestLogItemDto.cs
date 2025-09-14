using Domain = Movies.Domain.Models;

namespace MoviesApi.Models;

public record MovieSearchRequestLogItemDto
{
    public required Guid Id { get; init; } = Guid.NewGuid();
    public required string SearchToken { get; init; }
    public string? ImdbId { get; init; }
    public required double ProcessingTimeInMs { get; init; }
    public required DateTimeOffset TimeStamp { get; init; }
    public string? IpAddress { get; init; }

    public static MovieSearchRequestLogItemDto FromDomainModel(Domain.MovieSearchRequestLogItem domainModel)
        => new()
        {
            Id = domainModel.Id,
            SearchToken = domainModel.SearchToken,
            ImdbId = domainModel.ImdbId,
            ProcessingTimeInMs = domainModel.ProcessingTime.TotalMilliseconds,
            TimeStamp = domainModel.TimeStamp.ToLocalTime(),
            IpAddress = domainModel.IpAddress
        };
}
