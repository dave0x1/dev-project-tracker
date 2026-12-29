namespace DevProjectTracker.Domain;

/// <summary>
/// Pure dashboard aggregation rules for project card ordering and effective-status counts.
/// </summary>
public static class ProjectDashboard
{
    public static IReadOnlyList<Project> OrderCards(IEnumerable<Project> projects, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(projects);

        return projects
            .OrderBy(project => GetStatusRank(ProjectStatusCalculator.GetEffectiveStatus(project, today)))
            .ThenBy(project => project.ProposedEndDate is null)
            .ThenBy(project => project.ProposedEndDate)
            .ThenBy(project => project.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(project => project.Id)
            .ToList();
    }

    public static IReadOnlyDictionary<EffectiveProjectStatus, int> CountByEffectiveStatus(
        IEnumerable<Project> projects,
        DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(projects);

        var counts = Enum.GetValues<EffectiveProjectStatus>()
            .ToDictionary(status => status, _ => 0);

        foreach (var project in projects)
        {
            var effectiveStatus = ProjectStatusCalculator.GetEffectiveStatus(project, today);
            counts[effectiveStatus]++;
        }

        return counts;
    }

    private static int GetStatusRank(EffectiveProjectStatus status)
    {
        return status switch
        {
            EffectiveProjectStatus.Behind => 0,
            EffectiveProjectStatus.Ongoing => 1,
            EffectiveProjectStatus.NotStarted => 2,
            EffectiveProjectStatus.Paused => 3,
            EffectiveProjectStatus.Done => 4,
            _ => int.MaxValue
        };
    }
}
