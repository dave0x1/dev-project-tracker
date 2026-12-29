namespace DevProjectTracker.Domain;

public static class TaskPriorityLabels
{
    public static string ToDisplayLabel(this TaskPriority priority)
    {
        return priority switch
        {
            TaskPriority.None => "None",
            TaskPriority.Low => "Low",
            TaskPriority.Medium => "Medium",
            TaskPriority.High => "High",
            _ => priority.ToString()
        };
    }
}
