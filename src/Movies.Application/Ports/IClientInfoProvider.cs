namespace Movies.Application.Ports;

public interface IClientInfoProvider
{
    string? GetClientIp();
}
