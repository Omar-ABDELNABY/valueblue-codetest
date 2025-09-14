using Adapters.MongoDb.Configuration;
using Adapters.MongoDb.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Adapters.MongoDb.Tests.Integration;

public class TestBase
{
    private readonly IServiceProvider _serviceProvider;

    protected TestBase()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", false, true)
            .Build();

        var settings = configuration.GetSection("MongoDbAdapterSettings").Get<MongoDbAdapterSettings>()!;

        var serviceCollection = new ServiceCollection();

        serviceCollection.AddMongoDbAdapter(settings);

        _serviceProvider = serviceCollection.BuildServiceProvider();
    }

    protected T GetService<T>() where T : notnull => _serviceProvider.GetRequiredService<T>();
}
