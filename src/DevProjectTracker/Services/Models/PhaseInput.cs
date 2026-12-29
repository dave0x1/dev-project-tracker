namespace DevProjectTracker.Services.Models;

/// <summary>
/// Values supplied when creating or renaming a phase. Validation happens in <see cref="PhaseService"/>.
/// </summary>
public sealed record PhaseInput(string? Name);
