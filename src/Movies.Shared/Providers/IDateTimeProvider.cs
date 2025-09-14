namespace Movies.Common.Providers;

public interface IDateTimeProvider
{
    DateTimeOffset UtcNow { get; }
}
