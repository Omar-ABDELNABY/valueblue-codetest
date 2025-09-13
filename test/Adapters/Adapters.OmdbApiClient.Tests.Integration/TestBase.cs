using Adapters.OmdbApiClient.Configuration;
using Adapters.OmdbApiClient.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Adapters.OmdbApiClient.Tests.Integration;

public class TestBase
{
    private readonly IServiceProvider _serviceProvider;

    protected TestBase()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", false, true)
            .Build();

        var settings = configuration.GetSection("OmdbApiClientAdapterSettings").Get<OmdbApiClientAdapterSettings>()!;

        var serviceCollection = new ServiceCollection();

        serviceCollection.AddLogging(b => b.AddConsole());

        serviceCollection.AddOmdbApiClientAdapter(settings);

        _serviceProvider = serviceCollection.BuildServiceProvider();
    }

    protected T GetService<T>() where T : notnull => _serviceProvider.GetRequiredService<T>();
}
