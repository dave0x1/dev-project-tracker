using DevProjectTracker.Data;
using DevProjectTracker.Domain;
using DevProjectTracker.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace DevProjectTracker.Services;

public sealed class ProjectService(
    IDbContextFactory<AppDbContext> dbContextFactory,
    TimeProvider timeProvider)
{
    private const string ProjectNotFoundMessage = "Project was not found. It may have already been deleted.";

    public async Task<IReadOnlyList<Project>> ListAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var projects = await db.Projects
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        // Match the dashboard's case-insensitive name ordering (SQLite's default text order is
        // case-sensitive) with Id as a deterministic tie-breaker.
        return projects
            .OrderBy(project => project.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(project => project.Id)
            .ToList();
    }

    public async Task<Project?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(project => project.Id == id, cancellationToken);
    }

    /// <summary>
    /// Returns every project with its task progress counts. Only tasks owned by the project are counted;
    /// independent tasks are excluded.
    /// </summary>
    public async Task<IReadOnlyList<ProjectSummary>> ListSummariesAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var rows = await db.Projects
            .AsNoTracking()
            .Select(project => new
            {
                Project = project,
                CompletedTaskCount = project.Tasks.Count(task => task.IsDone),
                TotalTaskCount = project.Tasks.Count
            })
            .ToListAsync(cancellationToken);

        return rows
            .Select(row => new ProjectSummary(row.Project, row.CompletedTaskCount, row.TotalTaskCount))
            .ToList();
    }

    /// <summary>
    /// Returns a project with its task progress counts, or null when the project does not exist.
    /// </summary>
    public async Task<ProjectSummary?> GetSummaryAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var row = await db.Projects
            .AsNoTracking()
            .Where(project => project.Id == id)
            .Select(project => new
            {
                Project = project,
                CompletedTaskCount = project.Tasks.Count(task => task.IsDone),
                TotalTaskCount = project.Tasks.Count
            })
            .FirstOrDefaultAsync(cancellationToken);

        return row is null
            ? null
            : new ProjectSummary(row.Project, row.CompletedTaskCount, row.TotalTaskCount);
    }

    public async Task<Project> CreateAsync(ProjectInput input, CancellationToken cancellationToken = default)
    {
        var validInput = ValidateAndNormalize(input);
        var now = timeProvider.GetUtcNow();

        var project = new Project
        {
            Name = validInput.Name,
            Description = validInput.Description,
            Status = validInput.Status,
            StartDate = validInput.StartDate,
            ProposedEndDate = validInput.ProposedEndDate,
            CreatedAt = now,
            UpdatedAt = now
        };

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        db.Projects.Add(project);
        await db.SaveChangesAsync(cancellationToken);

        return project;
    }

    public async Task<Project> UpdateAsync(
        int id,
        ProjectInput input,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var project = await db.Projects.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (project is null)
        {
            throw new ServiceNotFoundException(ProjectNotFoundMessage);
        }

        // Check existence before input validation so a stale update always reports the missing
        // record and callers can close/reload stale forms.
        var validInput = ValidateAndNormalize(input);

        project.Name = validInput.Name;
        project.Description = validInput.Description;
        project.Status = validInput.Status;
        project.StartDate = validInput.StartDate;
        project.ProposedEndDate = validInput.ProposedEndDate;
        project.UpdatedAt = timeProvider.GetUtcNow();

        await db.SaveChangesAsync(cancellationToken);

        return project;
    }

    /// <summary>
    /// Returns the current phase and task counts for the delete confirmation, or null when the project
    /// no longer exists.
    /// </summary>
    public async Task<ProjectDeleteSummary?> GetDeleteSummaryAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Projects
            .AsNoTracking()
            .Where(project => project.Id == id)
            .Select(project => new ProjectDeleteSummary(
                project.Name,
                project.Phases.Count,
                project.Tasks.Count))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var project = await db.Projects.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (project is null)
        {
            throw new ServiceNotFoundException(ProjectNotFoundMessage);
        }

        db.Projects.Remove(project);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static ValidatedProject ValidateAndNormalize(ProjectInput input)
    {
        var errors = new List<string>();

        var name = input.Name?.Trim() ?? string.Empty;
        if (name.Length == 0)
        {
            errors.Add("Project name is required.");
        }

        if (!Enum.IsDefined(input.Status))
        {
            errors.Add("Project status must be Not started, Ongoing, Paused, or Done.");
        }

        if (input.StartDate is { } startDate
            && input.ProposedEndDate is { } proposedEndDate
            && proposedEndDate < startDate)
        {
            errors.Add("Proposed end date must be on or after the start date.");
        }

        if (errors.Count > 0)
        {
            throw new ServiceValidationException(errors);
        }

        var description = string.IsNullOrWhiteSpace(input.Description)
            ? null
            : input.Description.Trim();

        return new ValidatedProject(
            name,
            description,
            input.Status,
            input.StartDate,
            input.ProposedEndDate);
    }

    private sealed record ValidatedProject(
        string Name,
        string? Description,
        ProjectStatus Status,
        DateOnly? StartDate,
        DateOnly? ProposedEndDate);
}
