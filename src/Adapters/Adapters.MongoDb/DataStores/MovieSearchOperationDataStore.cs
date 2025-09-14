using Adapters.MongoDb.Configuration;
using Adapters.MongoDb.Models;
using MongoDB.Bson;
using MongoDB.Driver;
using Movies.Domain.Exceptions;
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

    public async Task<MovieSearchRequestLogItem> GetByIdAsync( Guid id, CancellationToken cancellationToken = default) =>
        await ExecuteSafeAsync(async () =>
        {
            var document = await Collection.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
            return document?.ToDomain();
        }) ?? throw new MovieSearchRequestLogItemNotFoundException($"No search log item found with Id: {id}");

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        await ExecuteSafeAsync(async () => await Collection.DeleteOneAsync(x => x.Id == id, cancellationToken));

    public async Task<IReadOnlyList<MovieSearchRequestLogItem>> SearchByDatePeriodAsync(DateTimeOffset from, DateTimeOffset to, CancellationToken cancellationToken = default) =>
        await ExecuteSafeAsync(async () =>
        {
            var filter = Builders<MovieSearchOperationDocument>.Filter.Gte(d => d.TimeStamp, from.UtcDateTime)
                         & Builders<MovieSearchOperationDocument>.Filter.Lte(d => d.TimeStamp, to.UtcDateTime);

            var docs = await Collection.Find(filter).SortBy(d => d.TimeStamp).ToListAsync(cancellationToken);
            return docs.Select(d => d.ToDomain()).ToList();
        });

    public async Task<IReadOnlyList<MovieSearchDailyUsage>> GetMovieSearchDailyUsageAsync(CancellationToken cancellationToken = default) =>
        await ExecuteSafeAsync(async () => await GetMovieSearchDailyUsageInternalAsync(cancellationToken));

    private async Task<IReadOnlyList<MovieSearchDailyUsage>> GetMovieSearchDailyUsageInternalAsync(CancellationToken cancellationToken = default)
    {
        var pipeline = Collection.Aggregate()
            .Group(new BsonDocument
            {
                { "_id", new BsonDocument("$dateTrunc", new BsonDocument
                    {
                        { "date", "$timestamp" },
                        { "unit", "day" }
                    })
                },
                { "count", new BsonDocument("$sum", 1) }
            })
            .Sort(new BsonDocument("_id", 1));

        var results = await pipeline.ToListAsync(cancellationToken);

        return results.Select(doc =>
        {
            var id = doc["_id"];
            DateTime utcDate;

            if (id.BsonType == BsonType.DateTime)
            {
                utcDate = id.ToUniversalTime();
            }
            else
            {
                throw new DataStoreException($"Unexpected _id BSON type: {id.BsonType}. Expected a Date (BsonDateTime) from $dateTrunc.");
            }

            return new MovieSearchDailyUsage
            {
                Date  = DateOnly.FromDateTime(utcDate),
                Count = (uint)doc["count"].AsInt32
            };
        }).ToList();
    }
}
