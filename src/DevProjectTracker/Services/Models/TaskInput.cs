using DevProjectTracker.Domain;

namespace DevProjectTracker.Services.Models;

/// <summary>
/// Values supplied when creating or updating a task. Placement and other validation happens in
/// <see cref="TaskService"/>.
/// </summary>
public sealed record TaskInput(
    string? Title,
    string? Notes = null,
    int? ProjectId = null,
    int? PhaseId = null,
    DateOnly? DueDate = null,
    TaskPriority Priority = TaskPriority.None,
    bool IsDone = false);
