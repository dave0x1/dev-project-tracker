namespace DevProjectTracker.Services.Models;

/// <summary>
/// Information shown in the phase delete confirmation. <see cref="TaskCount"/> is the number of
/// tasks inside the phase, which will be deleted with it.
/// </summary>
public sealed record PhaseDeleteSummary(string Name, int TaskCount);
