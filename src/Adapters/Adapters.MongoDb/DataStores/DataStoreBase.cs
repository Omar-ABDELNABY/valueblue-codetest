using Adapters.MongoDb.Configuration;
using Adapters.MongoDb.Models;
using MongoDB.Driver;
using Movies.Domain.Exceptions;

namespace Adapters.MongoDb.DataStores;

internal abstract class DataStoreBase
{
    protected readonly IMongoCollection<MovieSearchOperationDocument> Collection;
    protected abstract string CollectionName { get; }

    protected DataStoreBase(MongoDbAdapterSettings settings)
    {
        var client = new MongoClient(settings.ConnectionString);
        var database = client.GetDatabase(settings.DatabaseName);
        Collection = database.GetCollection<MovieSearchOperationDocument>(CollectionName);
    }

    protected async Task<TResult> ExecuteSafeAsync<TResult>(Func<Task<TResult>> action)
    {
        try
        {
            return await action();
        }
        catch (Exception ex)
        {
            throw new DataStoreException("Unexpected repository failure", ex);
        }
    }

    protected async Task ExecuteSafeAsync(Func<Task> action)
    {
        await ExecuteSafeAsync(async () =>
        {
            await action();
            return true;
        });
    }
}
