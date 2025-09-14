using System.Net.Http.Json;
using Adapters.OmdbApiClient.Configuration;
using Adapters.OmdbApiClient.Constants;
using Movies.Domain.Models;
using Movies.Domain.Ports;
using ResponseModels = Adapters.OmdbApiClient.Models;

namespace Adapters.OmdbApiClient.Clients;

public class OmdbApiClient : IMovieSearchPort
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly OmdbApiClientAdapterSettings _settings;

    public OmdbApiClient(IHttpClientFactory httpClientFactory, OmdbApiClientAdapterSettings settings)
    {
        _httpClientFactory = httpClientFactory;
        _settings = settings;
    }

    public async Task<MovieSearchResponse> SearchByTokenAsync(string searchToken, CancellationToken cancellationToken = default)
    {
        using var httpClient = _httpClientFactory.CreateClient(ClientConstants.OmdbApiClientName);

        var movieSearchResponse = await httpClient.GetFromJsonAsync<ResponseModels.MovieSearchResponse>(
            $"?apikey={_settings.ApiKey}&t={searchToken}", cancellationToken) ?? throw new InvalidOperationException("Empty response body");

        return movieSearchResponse.ToDomain();
    }
}
