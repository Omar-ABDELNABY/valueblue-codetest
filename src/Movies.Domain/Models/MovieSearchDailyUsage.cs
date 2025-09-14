namespace Movies.Domain.Models;

public record MovieSearchDailyUsage
{
    public required DateOnly Date { get; init; }
    public required uint Count { get; init; }
}
