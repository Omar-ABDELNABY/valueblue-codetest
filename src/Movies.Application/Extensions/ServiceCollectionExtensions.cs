using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Movies.Application.Services;
using Movies.Common.Providers;

namespace Movies.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.TryAddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddScoped<ISearchRequestLogService, SearchRequestLogService>();
        services.AddScoped<IMovieSearchService, MovieSearchService>();

        return services;
    }
}
