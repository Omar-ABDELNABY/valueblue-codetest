using System.Net.Http.Json;
using Adapters.OmdbApiClient.Configuration;
using Adapters.OmdbApiClient.Constants;
using Movies.Domain.Models;
using Movies.Domain.Ports;
using ResponseModels = Adapters.OmdbApiClient.Models;

namespace Adapters.OmdbApiClient.Clients;

public class OmdbApiClient(IHttpClientFactory httpClientFactory, OmdbApiClientAdapterSettings settings)
    : IMovieSearchPort
{
    public async Task<MovieSearchResponse> SearchByTokenAsync(string searchToken, CancellationToken cancellationToken = default)
    {
        using var httpClient = httpClientFactory.CreateClient(ClientConstants.OmdbApiClientName);

        var movieSearchResponse = await httpClient.GetFromJsonAsync<ResponseModels.MovieSearchResponse>(
            $"?apikey={settings.ApiKey}&t={searchToken}", cancellationToken) ?? throw new InvalidOperationException("Empty response body");

        return movieSearchResponse.ToDomain();
    }
}
