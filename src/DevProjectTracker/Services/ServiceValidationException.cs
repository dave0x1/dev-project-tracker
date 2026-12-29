namespace DevProjectTracker.Services;

/// <summary>
/// Thrown when a service rejects user input. The messages are safe to show in the UI.
/// </summary>
public sealed class ServiceValidationException : Exception
{
    public IReadOnlyList<string> Errors { get; }

    public ServiceValidationException(string error)
        : this(new[] { error })
    {
    }

    public ServiceValidationException(IEnumerable<string> errors)
        : this(errors.ToArray())
    {
    }

    private ServiceValidationException(string[] errors)
        : base(string.Join(Environment.NewLine, errors))
    {
        if (errors.Length == 0)
        {
            throw new ArgumentException("At least one validation error is required.", nameof(errors));
        }

        Errors = Array.AsReadOnly(errors);
    }
}
