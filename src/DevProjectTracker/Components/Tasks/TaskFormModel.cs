using System.ComponentModel.DataAnnotations;
using DevProjectTracker.Domain;
using DevProjectTracker.Services.Models;

namespace DevProjectTracker.Components.Tasks;

public sealed class TaskFormModel : IValidatableObject
{
    [Required(ErrorMessage = "Task title is required.")]
    public string Title { get; set; } = string.Empty;

    public string? Notes { get; set; }

    public int? ProjectId { get; set; }

    public int? PhaseId { get; set; }

    public DateOnly? DueDate { get; set; }

    public TaskPriority Priority { get; set; } = TaskPriority.None;

    public bool IsDone { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PhaseId is not null && ProjectId is null)
        {
            yield return new ValidationResult(
                "A phase can only be selected when a project is selected.",
                new[] { nameof(PhaseId) });
        }
    }

    public TaskInput ToInput()
    {
        return new TaskInput(Title, Notes, ProjectId, PhaseId, DueDate, Priority, IsDone);
    }

    public static TaskFormModel ForCreate(int? projectId, int? phaseId)
    {
        return new TaskFormModel
        {
            ProjectId = projectId,
            PhaseId = phaseId
        };
    }

    public static TaskFormModel ForEdit(TaskItem task)
    {
        return new TaskFormModel
        {
            Title = task.Title,
            Notes = task.Notes,
            ProjectId = task.ProjectId,
            PhaseId = task.PhaseId,
            DueDate = task.DueDate,
            Priority = task.Priority,
            IsDone = task.IsDone
        };
    }
}
