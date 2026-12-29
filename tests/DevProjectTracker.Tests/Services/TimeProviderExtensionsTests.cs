using DevProjectTracker.Services;

namespace DevProjectTracker.Tests.Services;

public sealed class TimeProviderExtensionsTests
{
    [Fact]
    public void GetLocalToday_UsesTheLocalTimeZoneDate()
    {
        var utcNow = new DateTimeOffset(2026, 12, 29, 23, 30, 0, TimeSpan.Zero);
        var timeZone = TimeZoneInfo.CreateCustomTimeZone(
            "Test/PlusTwo",
            TimeSpan.FromHours(2),
            "Test Plus Two",
            "Test Plus Two");
        var timeProvider = new ZonedTimeProvider(utcNow, timeZone);

        var today = timeProvider.GetLocalToday();

        Assert.Equal(new DateOnly(2026, 12, 30), today);
    }

    private sealed class ZonedTimeProvider(DateTimeOffset utcNow, TimeZoneInfo localTimeZone) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
        {
            return utcNow;
        }

        public override TimeZoneInfo LocalTimeZone
        {
            get { return localTimeZone; }
        }
    }
}
