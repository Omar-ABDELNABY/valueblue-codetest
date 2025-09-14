using Adapters.MongoDb.Configuration;
using Adapters.MongoDb.Models;
using MongoDB.Bson;
using MongoDB.Driver;
using Movies.Domain.Models;
using Movies.Domain.Ports;

namespace Adapters.MongoDb.DataStores;

internal sealed class MovieSearchRequestsLogDataStore(MongoDbAdapterSettings settings) : DataStoreBase(settings), IMovieSearchRequestsLogPort
{
    protected override string CollectionName => "movie_search_requests_log";

    public async Task AddAsync(MovieSearchRequestLogItem movieSearchRequestLogItem, CancellationToken cancellationToken = default) =>
        await ExecuteSafeAsync(async () =>
        {
            var document = MovieSearchOperationDocument.FromDomain(movieSearchRequestLogItem);
            await Collection.InsertOneAsync(document, cancellationToken: cancellationToken);
        });

    public async Task<IReadOnlyList<MovieSearchRequestLogItem>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await ExecuteSafeAsync(async () =>
        {
            var documents = await Collection.Find(_ => true).ToListAsync(cancellationToken);
            return documents.Select(d => d.ToDomain()).ToList().AsReadOnly();
        });

    public async Task<MovieSearchRequestLogItem?> GetByIdAsync( Guid id, CancellationToken cancellationToken = default) =>
        await ExecuteSafeAsync(async () =>
        {
            var document = await Collection.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
            return document?.ToDomain();
        });

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        await ExecuteSafeAsync(async () => await Collection.DeleteOneAsync(x => x.Id == id, cancellationToken));

    public async Task<IReadOnlyList<MovieSearchRequestLogItem>> SearchByDatePeriodAsync(DateTimeOffset from, DateTimeOffset to, CancellationToken cancellationToken = default) =>
        await ExecuteSafeAsync(async () =>
        {
            var filter = Builders<MovieSearchOperationDocument>.Filter.Gte(d => d.TimeStamp, from.UtcDateTime)
                         & Builders<MovieSearchOperationDocument>.Filter.Lte(d => d.TimeStamp, to.UtcDateTime);

            var docs = await Collection.Find(filter).ToListAsync(cancellationToken);
            return docs.Select(d => d.ToDomain()).ToList();
        });

    public async Task<IReadOnlyList<MovieSearchDailyUsage>> GetMovieSearchDailyUsageAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken = default) =>
        await ExecuteSafeAsync(async () => await GetMovieSearchDailyUsageInternalAsync(from, to, cancellationToken));

    private async Task<IReadOnlyList<MovieSearchDailyUsage>> GetMovieSearchDailyUsageInternalAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken = default)
    {
        var fromUtc = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toUtc = to.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

        var match = Builders<MovieSearchOperationDocument>.Filter.Gte(d => d.TimeStamp, fromUtc)
                    & Builders<MovieSearchOperationDocument>.Filter.Lte(d => d.TimeStamp, toUtc);

        // Use BsonDocument for full aggregation control
        var pipeline = Collection.Aggregate()
            .Match(match)
            .Group(
                new BsonDocument
                {
                    { "_id", new BsonDocument
                        {
                            { "day", new BsonDocument("$dateToString", new BsonDocument
                                {
                                    { "format", "%d-%m-%Y" },
                                    { "date", "$timestamp" }
                                })
                            }
                        }
                    },
                    { "count", new BsonDocument("$sum", 1) }
                })
            .Sort(new BsonDocument("_id.day", 1));

        var results = await pipeline.ToListAsync(cancellationToken);

        return results
            .Select(r => new MovieSearchDailyUsage
            {
                Date = DateOnly.ParseExact(r["_id"]["day"].AsString, "dd-MM-yyyy", null),
                Count = (uint)r["count"].AsInt32
            })
            .ToList();
    }
}
