using Adapters.MongoDb.Configuration;
using Adapters.MongoDb.DataStores;
using Microsoft.Extensions.DependencyInjection;
using Movies.Domain.Ports;

namespace Adapters.MongoDb.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMongoDbAdapter(this IServiceCollection services, MongoDbAdapterSettings settings)
    {
        services.AddSingleton(settings);

        services.AddScoped<IMovieSearchRequestsLogPort, MovieSearchRequestsLogDataStore>();

        return services;
    }
}
