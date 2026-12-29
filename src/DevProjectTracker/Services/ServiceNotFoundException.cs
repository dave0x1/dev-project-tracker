namespace DevProjectTracker.Services;

/// <summary>
/// Thrown when an operation targets a record that no longer exists. The message is safe to show in the UI.
/// </summary>
public sealed class ServiceNotFoundException : Exception
{
    public ServiceNotFoundException(string message)
        : base(message)
    {
    }
}
