namespace DevProjectTracker.Domain;

public static class ProjectStatusLabels
{
    public static string ToDisplayLabel(this ProjectStatus status)
    {
        return status switch
        {
            ProjectStatus.NotStarted => "Not started",
            ProjectStatus.Ongoing => "Ongoing",
            ProjectStatus.Paused => "Paused",
            ProjectStatus.Done => "Done",
            _ => status.ToString()
        };
    }

    public static string ToDisplayLabel(this EffectiveProjectStatus status)
    {
        return status switch
        {
            EffectiveProjectStatus.Behind => "Behind",
            EffectiveProjectStatus.Ongoing => "Ongoing",
            EffectiveProjectStatus.NotStarted => "Not started",
            EffectiveProjectStatus.Paused => "Paused",
            EffectiveProjectStatus.Done => "Done",
            _ => status.ToString()
        };
    }
}
