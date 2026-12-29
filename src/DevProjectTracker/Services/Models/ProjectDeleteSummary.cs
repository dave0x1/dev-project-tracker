namespace DevProjectTracker.Services.Models;

/// <summary>
/// Counts shown in the project delete confirmation. Tasks inside the project's phases are
/// already included in <see cref="TaskCount"/>; independent tasks are not counted.
/// </summary>
public sealed record ProjectDeleteSummary(string Name, int PhaseCount, int TaskCount);
