using Movies.Application.Ports;

namespace MoviesApi.Ports;

public class HttpContextClientInfoProvider(IHttpContextAccessor httpContextAccessor) : IClientInfoProvider
{
    public string? GetClientIp() =>
        httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
}
