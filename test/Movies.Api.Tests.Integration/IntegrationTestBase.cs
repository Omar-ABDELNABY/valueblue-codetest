using Movies.Api.Tests.Integration.Constants;
using MoviesApi.Auth;

namespace Movies.Api.Tests.Integration;

[Collection("WebApplicationFactory")]
public abstract class IntegrationTestBase : IClassFixture<CustomWebApplicationFactory>
{
    protected readonly CustomWebApplicationFactory Factory;

    protected IntegrationTestBase(CustomWebApplicationFactory factory)
    {
        Factory = factory;
    }

    protected HttpClient GetHttpClient(bool isAuthenticated = true)
    {
        var client = Factory.CreateClient();

        if (isAuthenticated)
        {
            client.DefaultRequestHeaders.Add(ApiKeyAuthenticationOptions.ApiKeyHeaderName, TestKeys.ValidAdmin);
        }
        return client;
    }
}
