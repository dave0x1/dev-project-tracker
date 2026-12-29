namespace DevProjectTracker.Domain;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ProjectStatus Status { get; set; } = ProjectStatus.NotStarted;
    public DateOnly? StartDate { get; set; }
    public DateOnly? ProposedEndDate { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public ICollection<Phase> Phases { get; set; } = new List<Phase>();
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
