using Adapters.MongoDb.Configuration;
using Adapters.MongoDb.Models;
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

    public async Task<IReadOnlyList<MovieSearchRequestLogItem>> GetAllAsync() =>
        await ExecuteSafeAsync(async () =>
        {
            var documents = await Collection.Find(_ => true).ToListAsync();
            return documents.Select(d => d.ToDomain()).ToList().AsReadOnly();
        });

    public async Task<MovieSearchRequestLogItem?> GetByIdAsync( Guid id, CancellationToken cancellationToken = default) =>
        await ExecuteSafeAsync(async () =>
        {
            var document = await Collection.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
            return document?.ToDomain();
        });


}
