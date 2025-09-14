using Domain = Movies.Domain.Models;

namespace MoviesApi.Models;

public record MovieSearchDailyUsageDto
{
    public required DateOnly Date { get; init; }
    public required uint Count { get; init; }

    public static MovieSearchDailyUsageDto FromDomainModel(Domain.MovieSearchDailyUsage domainModel)
        => new()
        {
            Date = domainModel.Date,
            Count = domainModel.Count
        };
}
