using DevProjectTracker.Domain;

namespace DevProjectTracker.Services.Models;

/// <summary>
/// A project plus the task counts used to display its progress. Counts include all tasks
/// owned by the project (phased and unphased) and exclude independent tasks.
/// </summary>
public sealed record ProjectSummary(Project Project, int CompletedTaskCount, int TotalTaskCount)
{
    public ProjectProgress Progress => new(CompletedTaskCount, TotalTaskCount);
}
