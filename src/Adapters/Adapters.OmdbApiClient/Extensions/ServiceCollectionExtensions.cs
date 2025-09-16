using Adapters.OmdbApiClient.Clients;
using Adapters.OmdbApiClient.Configuration;
using Adapters.OmdbApiClient.Constants;
using Adapters.OmdbApiClient.DelegatingHandlers;
using Microsoft.Extensions.DependencyInjection;
using Movies.Domain.Ports;

namespace Adapters.OmdbApiClient.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddOmdbApiClientAdapter(this IServiceCollection services, OmdbApiClientAdapterSettings settings)
    {
        services.AddSingleton(settings);

        services.AddTransient<ErrorLogHandler>();

        services.AddMemoryCache();

        services.AddHttpClient(ClientConstants.OmdbApiClientName, client =>
            {
                client.BaseAddress = new Uri(settings.BaseUrl);
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            })
            .AddHttpMessageHandler<ErrorLogHandler>();

        services.AddScoped<IMovieSearchPort, Clients.OmdbApiClient>();

        services.Decorate<IMovieSearchPort, CachedOmdbApiClient>();

        return services;
    }
}
