namespace DevProjectTracker.Domain;

/// <summary>
/// Completed and total task counts for a project with display-derived values.
/// Progress is always calculated from tasks; it is never stored.
/// </summary>
public sealed record ProjectProgress
{
    public ProjectProgress(int completedCount, int totalCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(completedCount);
        ArgumentOutOfRangeException.ThrowIfNegative(totalCount);

        if (completedCount > totalCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(completedCount),
                completedCount,
                "Completed task count cannot exceed the total task count.");
        }

        CompletedCount = completedCount;
        TotalCount = totalCount;
    }

    public int CompletedCount { get; }

    public int TotalCount { get; }

    public bool HasTasks => TotalCount > 0;

    /// <summary>
    /// Fraction complete in the range 0 to 1. Zero when there are no tasks.
    /// </summary>
    public double Fraction => TotalCount == 0 ? 0d : (double)CompletedCount / TotalCount;

    /// <summary>
    /// Whole-number percentage in the range 0 to 100. Zero when there are no tasks.
    /// </summary>
    public int Percent => TotalCount == 0
        ? 0
        : (int)Math.Round(CompletedCount * 100d / TotalCount, MidpointRounding.AwayFromZero);

    public static ProjectProgress FromTasks(IEnumerable<TaskItem> tasks)
    {
        ArgumentNullException.ThrowIfNull(tasks);

        var completed = 0;
        var total = 0;

        foreach (var task in tasks)
        {
            total++;
            if (task.IsDone)
            {
                completed++;
            }
        }

        return new ProjectProgress(completed, total);
    }
}
