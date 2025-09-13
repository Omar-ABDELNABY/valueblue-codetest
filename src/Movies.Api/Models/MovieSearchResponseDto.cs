using Domain = Movies.Domain.Models;

namespace MoviesApi.Models;

public record MovieSearchResponseDto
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
    public string? ImdbRating { get; init; }
    public string? ImdbVotes { get; init; }
    public string? ImdbId { get; init; }

    public static MovieSearchResponseDto FromDomainModel(Domain.MovieSearchResponse domainModel)
        => new()
        {
            Title = domainModel.Title,
            Year = domainModel.Year,
            Rated = domainModel.Rated,
            Released = domainModel.Released,
            Runtime = domainModel.Runtime,
            Genre = domainModel.Genre,
            Director = domainModel.Director,
            Writer = domainModel.Writer,
            Actors = domainModel.Actors,
            Plot = domainModel.Plot,
            Language = domainModel.Language,
            Country = domainModel.Country,
            Awards = domainModel.Awards,
            Poster = domainModel.Poster,
            ImdbRating = domainModel.ImdbRating,
            ImdbVotes = domainModel.ImdbVotes,
            ImdbId = domainModel.ImdbId
        };
}
