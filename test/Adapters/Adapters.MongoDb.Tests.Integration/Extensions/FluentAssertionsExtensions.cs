using FluentAssertions;
using FluentAssertions.Equivalency;

namespace Adapters.MongoDb.Tests.Integration.Extensions;

public static class FluentAssertionsExtensions
{
    public static EquivalencyOptions<T> ApproximateUtcDateTimeOffsetAssertion<T>(this EquivalencyOptions<T> options,
        int accuracyInMilliSeconds = 1) =>
        options
            .Using<DateTimeOffset>(ctx => ctx.Subject.ToUniversalTime()
                .Should().BeCloseTo(ctx.Expectation.ToUniversalTime(), TimeSpan.FromMilliseconds(accuracyInMilliSeconds)))
            .WhenTypeIs<DateTimeOffset>();
}
