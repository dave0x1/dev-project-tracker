using DevProjectTracker.Domain;

namespace DevProjectTracker.Services.Models;

/// <summary>
/// Values supplied when creating or updating a project. Validation happens in <see cref="ProjectService"/>.
/// </summary>
public sealed record ProjectInput(
    string? Name,
    string? Description = null,
    ProjectStatus Status = ProjectStatus.NotStarted,
    DateOnly? StartDate = null,
    DateOnly? ProposedEndDate = null);
