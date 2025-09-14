using MoviesApi.Models;

namespace MoviesApi.Ports;

public class AppSettingsApiKeyStore(IConfiguration configuration) : IApiKeyStore
{
    private readonly List<ApiKey> _apiKeys = configuration
        .GetSection("Authentication:ApiKeys")
        .Get<List<ApiKey>>() ?? new List<ApiKey>();

    public ApiKey? FindByKey(string key) =>
        _apiKeys.FirstOrDefault(k => k.Key == key);
}
