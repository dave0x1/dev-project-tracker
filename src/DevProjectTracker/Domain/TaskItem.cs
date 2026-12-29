namespace DevProjectTracker.Domain;

public class TaskItem
{
    public int Id { get; set; }
    public int? ProjectId { get; set; }
    public int? PhaseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public bool IsDone { get; set; }
    public DateOnly? DueDate { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.None;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public Project? Project { get; set; }
    public Phase? Phase { get; set; }
}
