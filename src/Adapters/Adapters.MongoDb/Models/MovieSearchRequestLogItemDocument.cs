using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Movies.Domain.Models;

namespace Adapters.MongoDb.Models;

internal class MovieSearchOperationDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public required Guid Id { get; init; }

    [BsonElement("search_token")]
    public required string SearchToken { get; init; }

    [BsonElement("imdbID")]
    public required string ImdbId { get; init; }

    [BsonElement("processing_time_ms")]
    public required uint ProcessingTimeMs { get; init; }

    [BsonElement("timestamp")]
    public required DateTime TimeStamp { get; init; }

    [BsonElement("ip_address")]
    public required string IpAddress { get; init; }

    public MovieSearchRequestLogItem ToDomain()
        => new()
        {
            Id = Id,
            SearchToken = SearchToken,
            ImdbId = ImdbId,
            ProcessingTime = TimeSpan.FromMilliseconds(ProcessingTimeMs),
            TimeStamp = new DateTimeOffset(TimeStamp.ToUniversalTime()),
            IpAddress = IpAddress
        };

    public static MovieSearchOperationDocument FromDomain(MovieSearchRequestLogItem op)
        => new()
        {
            Id = op.Id,
            SearchToken = op.SearchToken,
            ImdbId = op.ImdbId,
            ProcessingTimeMs = (uint)op.ProcessingTime.TotalMilliseconds,
            TimeStamp = op.TimeStamp.DateTime.ToUniversalTime(),
            IpAddress = op.IpAddress
        };
}
