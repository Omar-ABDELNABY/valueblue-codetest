using MoviesApi.Models;

namespace MoviesApi.Ports;

public interface IApiKeyStore
{
    ApiKey? FindByKey(string key);
}
