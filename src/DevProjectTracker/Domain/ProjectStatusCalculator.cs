namespace DevProjectTracker.Domain;

/// <summary>
/// Pure calculation of a project's display status from its stored manual status, proposed end date,
/// and the local date. The clock is never read here.
/// </summary>
public static class ProjectStatusCalculator
{
    public static EffectiveProjectStatus GetEffectiveStatus(
        ProjectStatus status,
        DateOnly? proposedEndDate,
        DateOnly today)
    {
        return status switch
        {
            ProjectStatus.Done => EffectiveProjectStatus.Done,
            ProjectStatus.Paused => EffectiveProjectStatus.Paused,
            ProjectStatus.Ongoing => IsBehind(proposedEndDate, today)
                ? EffectiveProjectStatus.Behind
                : EffectiveProjectStatus.Ongoing,
            ProjectStatus.NotStarted => IsBehind(proposedEndDate, today)
                ? EffectiveProjectStatus.Behind
                : EffectiveProjectStatus.NotStarted,
            _ => throw new ArgumentOutOfRangeException(
                nameof(status),
                status,
                "Project status must be Not started, Ongoing, Paused, or Done.")
        };
    }

    public static EffectiveProjectStatus GetEffectiveStatus(Project project, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(project);

        return GetEffectiveStatus(project.Status, project.ProposedEndDate, today);
    }

    private static bool IsBehind(DateOnly? proposedEndDate, DateOnly today)
    {
        return proposedEndDate is { } endDate && today > endDate;
    }
}
