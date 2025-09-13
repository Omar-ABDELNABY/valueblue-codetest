using System.Text.Json;
using Microsoft.Extensions.Logging;
using Movies.Domain.Exceptions;

namespace Adapters.OmdbApiClient.DelegatingHandlers;

internal class ErrorLogHandler : DelegatingHandler
{
    private readonly ILogger<ErrorLogHandler> _logger;

    public ErrorLogHandler(ILogger<ErrorLogHandler> logger)
    {
        _logger = logger;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogDebug("Sending request to {Url}", request.RequestUri);

            var response = await base.SendAsync(request, cancellationToken);

            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Request to {Url} failed with HTTP {StatusCode}: {ReasonPhrase}",
                    request.RequestUri, response.StatusCode, response.ReasonPhrase);

                response.EnsureSuccessStatusCode();
            }

            // OMDb always returns 200 even if it's not found -> need to check the body
            if (!string.IsNullOrWhiteSpace(content))
            {
                try
                {
                    using var doc = JsonDocument.Parse(content);

                    if (doc.RootElement.TryGetProperty("Response", out var responseProp) &&
                        responseProp.GetString()?.Equals("False", StringComparison.OrdinalIgnoreCase) == true)
                    {
                        var errorMessage = doc.RootElement.TryGetProperty("Error", out var errorProp)
                            ? errorProp.GetString()
                            : "Unknown OMDb error";

                        _logger.LogError("Request to {Url} failed. Error: {Error}", request.RequestUri, errorMessage);

                        throw new MovieNotFoundException(errorMessage);
                    }
                }
                catch (JsonException ex)
                {
                    _logger.LogError(ex, "Invalid JSON received from {Url}", request.RequestUri);

                    throw new MovieNotFoundException("Invalid JSON received from OMDb");
                }
            }

            _logger.LogDebug("Request to {Url} succeeded with status code {StatusCode}",
                request.RequestUri, response.StatusCode);

            // Re-wrap content so it can still be read by downstream code
            response.Content = new StringContent(content);

            return response;
        }
        catch (Exception ex) when (ex is not MovieNotFoundException)
        {
            _logger.LogError(ex, "Error occurred while sending request to {Url}", request.RequestUri);
            throw;
        }
    }
}
