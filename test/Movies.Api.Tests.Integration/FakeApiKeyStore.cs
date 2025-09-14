using Movies.Api.Tests.Integration.Constants;
using MoviesApi.Models;
using MoviesApi.Ports;

namespace Movies.Api.Tests.Integration;

public class FakeApiKeyStore : IApiKeyStore
{
    private readonly List<ApiKey> _keys = new()
    {
        new ApiKey { Key = TestKeys.ValidAdmin, ClientId = "test-client", Roles = new List<string> { "Admin" } }
    };

    public ApiKey? FindByKey(string key) =>
        _keys.FirstOrDefault(k => k.Key == key);
}
