using DevProjectTracker.Data;
using DevProjectTracker.Domain;
using DevProjectTracker.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace DevProjectTracker.Services;

public sealed class PhaseService(
    IDbContextFactory<AppDbContext> dbContextFactory,
    TimeProvider timeProvider)
{
    private const string PhaseNotFoundMessage = "Phase was not found. It may have already been deleted.";
    private const string ProjectNotFoundMessage = "Project was not found. It may have already been deleted.";

    /// <summary>
    /// Returns a project's phases in creation order (oldest first).
    /// </summary>
    public async Task<IReadOnlyList<Phase>> ListByProjectAsync(
        int projectId,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var phases = await db.Phases
            .AsNoTracking()
            .Where(phase => phase.ProjectId == projectId)
            .ToListAsync(cancellationToken);

        // SQLite cannot ORDER BY DateTimeOffset columns, so creation order is applied in memory.
        return phases
            .OrderBy(phase => phase.CreatedAt)
            .ThenBy(phase => phase.Id)
            .ToList();
    }

    public async Task<Phase?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Phases
            .AsNoTracking()
            .FirstOrDefaultAsync(phase => phase.Id == id, cancellationToken);
    }

    public async Task<Phase> CreateAsync(
        int projectId,
        PhaseInput input,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var projectExists = await db.Projects
            .AsNoTracking()
            .AnyAsync(project => project.Id == projectId, cancellationToken);

        if (!projectExists)
        {
            throw new ServiceNotFoundException(ProjectNotFoundMessage);
        }

        // Check the target project before input validation so a stale create form reports the
        // missing project and the caller can close it and reload.
        var name = ValidateAndNormalize(input);

        var now = timeProvider.GetUtcNow();
        var phase = new Phase
        {
            ProjectId = projectId,
            Name = name,
            CreatedAt = now,
            UpdatedAt = now
        };

        db.Phases.Add(phase);
        await db.SaveChangesAsync(cancellationToken);

        return phase;
    }

    public async Task<Phase> UpdateAsync(
        int id,
        PhaseInput input,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var phase = await db.Phases.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (phase is null)
        {
            throw new ServiceNotFoundException(PhaseNotFoundMessage);
        }

        // Check existence before input validation so a stale update always reports the missing
        // record and callers can close/reload stale forms.
        var name = ValidateAndNormalize(input);

        phase.Name = name;
        phase.UpdatedAt = timeProvider.GetUtcNow();

        await db.SaveChangesAsync(cancellationToken);

        return phase;
    }

    /// <summary>
    /// Returns the phase name and the current number of tasks inside it for the delete confirmation,
    /// or null when the phase no longer exists.
    /// </summary>
    public async Task<PhaseDeleteSummary?> GetDeleteSummaryAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Phases
            .AsNoTracking()
            .Where(phase => phase.Id == id)
            .Select(phase => new PhaseDeleteSummary(phase.Name, phase.Tasks.Count))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var phase = await db.Phases.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (phase is null)
        {
            throw new ServiceNotFoundException(PhaseNotFoundMessage);
        }

        db.Phases.Remove(phase);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static string ValidateAndNormalize(PhaseInput input)
    {
        var name = input.Name?.Trim() ?? string.Empty;

        if (name.Length == 0)
        {
            throw new ServiceValidationException("Phase name is required.");
        }

        return name;
    }
}
