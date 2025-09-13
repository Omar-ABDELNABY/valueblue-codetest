
using System.Net;
using Adapters.OmdbApiClient.DelegatingHandlers;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using Movies.Domain.Exceptions;

namespace Adapters.OmdbApiClient.Tests.Unit.DelegatingHandlers;

public class ErrorLogHandlerTests
{
    private ErrorLogHandler CreateHandler(HttpResponseMessage responseMessage)
    {
        var mockLogger = new Mock<ILogger<ErrorLogHandler>>();

        var mockInnerHandler = new Mock<HttpMessageHandler>();
        mockInnerHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(responseMessage);

        return new ErrorLogHandler(mockLogger.Object)
        {
            InnerHandler = mockInnerHandler.Object
        };
    }

    [Fact]
    public async Task SendAsync_HttpFailure_ThrowsHttpRequestException()
    {
        var response = new HttpResponseMessage(HttpStatusCode.InternalServerError)
        {
            Content = new StringContent("{\"Response\":\"False\",\"Error\":\"Server error\"}")
        };

        var handler = CreateHandler(response);
        var invoker = new HttpMessageInvoker(handler);

        await Assert.ThrowsAsync<HttpRequestException>(async () =>
            await invoker.SendAsync(new HttpRequestMessage(HttpMethod.Get, "http://test"), CancellationToken.None));
    }

    [Fact]
    public async Task SendAsync_OmdbResponseFalse_ThrowsMovieNotFoundException()
    {
        var json = "{\"Response\":\"False\",\"Error\":\"Movie not found!\"}";
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json)
        };

        var handler = CreateHandler(response);
        var invoker = new HttpMessageInvoker(handler);

        var ex = await Assert.ThrowsAsync<MovieNotFoundException>(async () =>
            await invoker.SendAsync(new HttpRequestMessage(HttpMethod.Get, "http://test"), CancellationToken.None));

        Assert.Contains("Movie not found", ex.Message);
    }

    [Fact]
    public async Task SendAsync_OmdbResponseTrue_ReturnsResponseSuccessfully()
    {
        var json = "{\"Response\":\"True\",\"Title\":\"Face Off\"}";
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json)
        };

        var handler = CreateHandler(response);
        var invoker = new HttpMessageInvoker(handler);

        var result = await invoker.SendAsync(new HttpRequestMessage(HttpMethod.Get, "http://test"), CancellationToken.None);

        var content = await result.Content.ReadAsStringAsync();
        Assert.Contains("\"Title\":\"Face Off\"", content);
    }

    [Fact]
    public async Task SendAsync_InvalidJson_ThrowsMovieNotFoundException()
    {
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("invalid json")
        };

        var handler = CreateHandler(response);
        var invoker = new HttpMessageInvoker(handler);

        await Assert.ThrowsAsync<MovieNotFoundException>(async () =>
            await invoker.SendAsync(new HttpRequestMessage(HttpMethod.Get, "http://test"), CancellationToken.None));
    }
}
