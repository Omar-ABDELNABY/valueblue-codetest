using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using Movies.Application.Services;
using Movies.Domain.Ports;
using MoviesApi;
using MoviesApi.Ports;

namespace Movies.Api.Tests.Integration;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected internal Mock<IMovieSearchService> MockMovieSearchService { get; } = new(MockBehavior.Strict);
    protected internal Mock<IMovieSearchRequestsLogPort> MockMovieSearchRequestsLogPort { get; } = new(MockBehavior.Strict);

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder
            .UseContentRoot(".")
            .ConfigureAppConfiguration((_, conf) => conf.AddJsonFile("appsettings.json"))
            .ConfigureTestServices(ConfigureTestServices);

    private void ConfigureTestServices(IServiceCollection services)
    {
        services
            .AddMvc()
            .AddApplicationPart(typeof(Program).Assembly);

        services.RemoveAll<IApiKeyStore>();
        services.AddSingleton<IApiKeyStore>(new FakeApiKeyStore());
        RegisterMock(MockMovieSearchService);
        RegisterMock(MockMovieSearchRequestsLogPort);
        void RegisterMock<T>(Mock<T> mock) where T : class
        {
            services.RemoveAll<T>();
            services.AddSingleton<T>(mock.Object);
        }
    }
}
