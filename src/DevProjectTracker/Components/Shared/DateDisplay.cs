using System.Globalization;

namespace DevProjectTracker.Components.Shared;

internal static class DateDisplay
{
    public static string Format(DateOnly date)
    {
        return date.ToString("d MMM yyyy", CultureInfo.InvariantCulture);
    }
}
