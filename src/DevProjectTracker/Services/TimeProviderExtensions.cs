namespace DevProjectTracker.Services;

public static class TimeProviderExtensions
{
    /// <summary>
    /// Returns today's date in the local time zone of the supplied clock.
    /// </summary>
    public static DateOnly GetLocalToday(this TimeProvider timeProvider)
    {
        return DateOnly.FromDateTime(timeProvider.GetLocalNow().Date);
    }
}
