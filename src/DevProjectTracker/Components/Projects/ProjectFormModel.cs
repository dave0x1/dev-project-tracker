using System.ComponentModel.DataAnnotations;
using DevProjectTracker.Domain;
using DevProjectTracker.Services.Models;

namespace DevProjectTracker.Components.Projects;

public sealed class ProjectFormModel : IValidatableObject
{
    [Required(ErrorMessage = "Project name is required.")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public ProjectStatus Status { get; set; } = ProjectStatus.NotStarted;

    public DateOnly? StartDate { get; set; }

    public DateOnly? ProposedEndDate { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate is { } startDate
            && ProposedEndDate is { } proposedEndDate
            && proposedEndDate < startDate)
        {
            yield return new ValidationResult(
                "Proposed end date must be on or after the start date.",
                new[] { nameof(ProposedEndDate) });
        }
    }

    public ProjectInput ToInput()
    {
        return new ProjectInput(Name, Description, Status, StartDate, ProposedEndDate);
    }

    public static ProjectFormModel ForCreate(DateOnly today)
    {
        return new ProjectFormModel { StartDate = today };
    }

    public static ProjectFormModel ForEdit(Project project)
    {
        return new ProjectFormModel
        {
            Name = project.Name,
            Description = project.Description,
            Status = project.Status,
            StartDate = project.StartDate,
            ProposedEndDate = project.ProposedEndDate
        };
    }
}
