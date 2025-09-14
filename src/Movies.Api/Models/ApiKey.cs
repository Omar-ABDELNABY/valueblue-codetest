namespace MoviesApi.Models;

public record ApiKey
{
    public required string Key { get; init; }
    public required string ClientId { get; init; }
    public required IReadOnlyCollection<string> Roles { get; init; }
}
