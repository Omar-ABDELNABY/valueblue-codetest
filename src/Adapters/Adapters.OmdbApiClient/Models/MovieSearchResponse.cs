using Domain = Movies.Domain.Models;
using System.Text.Json.Serialization;

namespace Adapters.OmdbApiClient.Models;

internal record MovieSearchResponse
{
    public required string Title { get; init; }
    public required string Year { get; init; }
    public string? Rated { get; init; }
    public string? Released { get; init; }
    public string? Runtime { get; init; }
    public string? Genre { get; init; }
    public string? Director { get; init; }
    public string? Writer { get; init; }
    public string? Actors { get; init; }
    public string? Plot { get; init; }
    public string? Language { get; init; }
    public string? Country { get; init; }
    public string? Awards { get; init; }
    public string? Poster { get; init; }

    [JsonPropertyName("imdbRating")]
    public string? ImdbRating { get; init; }

    [JsonPropertyName("imdbVotes")]
    public string? ImdbVotes { get; init; }

    [JsonPropertyName("imdbID")]
    public string? ImdbId { get; init; }

    public Domain.MovieSearchResponse ToDomain() => new()
    {
        Title = Title,
        Year = Year,
        Rated = Rated,
        Released = Released,
        Runtime = Runtime,
        Genre = Genre,
        Director = Director,
        Writer = Writer,
        Actors = Actors,
        Plot = Plot,
        Language = Language,
        Country = Country,
        Awards = Awards,
        Poster = Poster,
        ImdbRating = ImdbRating,
        ImdbVotes = ImdbVotes,
        ImdbId = ImdbId
    };
}
