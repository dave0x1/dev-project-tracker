using DevProjectTracker.Data;
using DevProjectTracker.Domain;
using DevProjectTracker.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace DevProjectTracker.Services;

public sealed class TaskService(
    IDbContextFactory<AppDbContext> dbContextFactory,
    TimeProvider timeProvider)
{
    private const string TaskNotFoundMessage = "Task was not found. It may have already been deleted.";

    /// <summary>
    /// Returns all tasks owned by a project (phased and unphased) in task-list order: open tasks
    /// first, then due date (no date last), then creation time, then Id. Independent tasks and other
    /// projects' tasks are excluded.
    /// </summary>
    public async Task<IReadOnlyList<TaskItem>> ListByProjectAsync(
        int projectId,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var tasks = await db.Tasks
            .AsNoTracking()
            .Where(task => task.ProjectId == projectId)
            .ToListAsync(cancellationToken);

        return OrderForList(tasks);
    }

    /// <summary>
    /// Returns independent tasks (no project and no phase) in task-list order: open tasks first,
    /// then due date (no date last), then creation time, then Id.
    /// </summary>
    public async Task<IReadOnlyList<TaskItem>> ListIndependentAsync(
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var tasks = await db.Tasks
            .AsNoTracking()
            .Where(task => task.ProjectId == null && task.PhaseId == null)
            .ToListAsync(cancellationToken);

        return OrderForList(tasks);
    }

    public async Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Tasks
            .AsNoTracking()
            .FirstOrDefaultAsync(task => task.Id == id, cancellationToken);
    }

    public async Task<TaskItem> CreateAsync(
        TaskInput input,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var validInput = await ValidateAndNormalizeAsync(db, input, cancellationToken);

        var now = timeProvider.GetUtcNow();
        var task = new TaskItem
        {
            Title = validInput.Title,
            Notes = validInput.Notes,
            ProjectId = validInput.ProjectId,
            PhaseId = validInput.PhaseId,
            DueDate = validInput.DueDate,
            Priority = validInput.Priority,
            IsDone = validInput.IsDone,
            CreatedAt = now,
            UpdatedAt = now
        };

        db.Tasks.Add(task);
        await db.SaveChangesAsync(cancellationToken);

        return task;
    }

    public async Task<TaskItem> UpdateAsync(
        int id,
        TaskInput input,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var task = await db.Tasks.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (task is null)
        {
            throw new ServiceNotFoundException(TaskNotFoundMessage);
        }

        // Check existence before input validation so a stale update (including a task removed by
        // a phase/project cascade) reports the missing task instead of a validation error.
        var validInput = await ValidateAndNormalizeAsync(db, input, cancellationToken);

        task.Title = validInput.Title;
        task.Notes = validInput.Notes;
        task.ProjectId = validInput.ProjectId;
        task.PhaseId = validInput.PhaseId;
        task.DueDate = validInput.DueDate;
        task.Priority = validInput.Priority;
        task.IsDone = validInput.IsDone;
        task.UpdatedAt = timeProvider.GetUtcNow();

        await db.SaveChangesAsync(cancellationToken);

        return task;
    }

    public async Task<TaskItem> SetDoneAsync(
        int id,
        bool isDone,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var task = await db.Tasks.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (task is null)
        {
            throw new ServiceNotFoundException(TaskNotFoundMessage);
        }

        task.IsDone = isDone;
        task.UpdatedAt = timeProvider.GetUtcNow();

        await db.SaveChangesAsync(cancellationToken);

        return task;
    }

    /// <summary>
    /// Returns the task title for the delete confirmation, or null when the task no longer exists.
    /// </summary>
    public async Task<TaskDeleteSummary?> GetDeleteSummaryAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Tasks
            .AsNoTracking()
            .Where(task => task.Id == id)
            .Select(task => new TaskDeleteSummary(task.Title))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var task = await db.Tasks.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (task is null)
        {
            throw new ServiceNotFoundException(TaskNotFoundMessage);
        }

        db.Tasks.Remove(task);
        await db.SaveChangesAsync(cancellationToken);
    }

    // SQLite cannot ORDER BY DateTimeOffset columns, so creation-time tie-breaking and the rest of
    // the list order are applied in memory. Every task list uses this same ordering.
    private static List<TaskItem> OrderForList(IEnumerable<TaskItem> tasks)
    {
        return tasks
            .OrderBy(task => task.IsDone)
            .ThenBy(task => task.DueDate.HasValue ? 0 : 1)
            .ThenBy(task => task.DueDate)
            .ThenBy(task => task.CreatedAt)
            .ThenBy(task => task.Id)
            .ToList();
    }

    private static async Task<ValidatedTask> ValidateAndNormalizeAsync(
        AppDbContext db,
        TaskInput input,
        CancellationToken cancellationToken)
    {
        var errors = new List<string>();

        var title = input.Title?.Trim() ?? string.Empty;
        if (title.Length == 0)
        {
            errors.Add("Task title is required.");
        }

        if (!Enum.IsDefined(input.Priority))
        {
            errors.Add("Task priority must be None, Low, Medium, or High.");
        }

        if (input.PhaseId is not null && input.ProjectId is null)
        {
            errors.Add("A phase can only be selected when a project is selected.");
        }

        Project? project = null;
        if (input.ProjectId is int projectId)
        {
            project = await db.Projects
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == projectId, cancellationToken);

            if (project is null)
            {
                errors.Add("Selected project was not found.");
            }
        }

        if (input.PhaseId is int phaseId && input.ProjectId is not null)
        {
            var phaseProjectId = await db.Phases
                .AsNoTracking()
                .Where(phase => phase.Id == phaseId)
                .Select(phase => (int?)phase.ProjectId)
                .FirstOrDefaultAsync(cancellationToken);

            if (phaseProjectId is null)
            {
                errors.Add("Selected phase was not found.");
            }
            else if (project is not null && phaseProjectId != project.Id)
            {
                errors.Add("The selected phase does not belong to the selected project.");
            }
        }

        if (errors.Count > 0)
        {
            throw new ServiceValidationException(errors);
        }

        var notes = string.IsNullOrWhiteSpace(input.Notes) ? null : input.Notes.Trim();

        return new ValidatedTask(
            title,
            notes,
            input.ProjectId,
            input.PhaseId,
            input.DueDate,
            input.Priority,
            input.IsDone);
    }

    private sealed record ValidatedTask(
        string Title,
        string? Notes,
        int? ProjectId,
        int? PhaseId,
        DateOnly? DueDate,
        TaskPriority Priority,
        bool IsDone);
}
