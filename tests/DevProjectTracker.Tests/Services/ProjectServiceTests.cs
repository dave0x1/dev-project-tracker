using DevProjectTracker.Domain;
using DevProjectTracker.Services;
using DevProjectTracker.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace DevProjectTracker.Tests.Services;

public sealed class ProjectServiceTests : IDisposable
{
    private static readonly DateTimeOffset InitialTime = new(2026, 12, 29, 12, 0, 0, TimeSpan.Zero);

    private readonly SqliteTestDatabase _database = new();
    private readonly FakeTimeProvider _timeProvider = new(InitialTime);
    private readonly ProjectService _service;

    public ProjectServiceTests()
    {
        _service = new ProjectService(_database.Factory, _timeProvider);
    }

    public void Dispose()
    {
        _database.Dispose();
    }

    [Fact]
    public async Task CreateAsync_WithMinimalInput_AppliesDefaultsAndTrims()
    {
        var created = await _service.CreateAsync(new ProjectInput("  Dev Project Tracker  ", "   "));

        Assert.True(created.Id > 0);
        Assert.Equal("Dev Project Tracker", created.Name);
        Assert.Null(created.Description);
        Assert.Equal(ProjectStatus.NotStarted, created.Status);
        Assert.Null(created.StartDate);
        Assert.Null(created.ProposedEndDate);
        Assert.Equal(InitialTime, created.CreatedAt);
        Assert.Equal(InitialTime, created.UpdatedAt);

        var loaded = await _service.GetByIdAsync(created.Id);
        Assert.NotNull(loaded);
        Assert.Equal("Dev Project Tracker", loaded.Name);
        Assert.Null(loaded.Description);
        Assert.Equal(ProjectStatus.NotStarted, loaded.Status);
        Assert.Null(loaded.StartDate);
        Assert.Null(loaded.ProposedEndDate);
        Assert.Equal(InitialTime, loaded.CreatedAt);
        Assert.Equal(InitialTime, loaded.UpdatedAt);
    }

    [Fact]
    public async Task CreateAsync_SavesAllFieldsTrimmed()
    {
        var created = await _service.CreateAsync(new ProjectInput(
            "  Tracker  ",
            "  A local dashboard.\nSecond line.  ",
            ProjectStatus.Ongoing,
            new DateOnly(2026, 12, 30),
            new DateOnly(2027, 1, 15)));

        var loaded = await _service.GetByIdAsync(created.Id);

        Assert.NotNull(loaded);
        Assert.Equal("Tracker", loaded.Name);
        Assert.Equal("A local dashboard.\nSecond line.", loaded.Description);
        Assert.Equal(ProjectStatus.Ongoing, loaded.Status);
        Assert.Equal(new DateOnly(2026, 12, 30), loaded.StartDate);
        Assert.Equal(new DateOnly(2027, 1, 15), loaded.ProposedEndDate);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public async Task CreateAsync_WithBlankName_ThrowsAndSavesNothing(string name)
    {
        var exception = await Assert.ThrowsAsync<ServiceValidationException>(
            () => _service.CreateAsync(new ProjectInput(name)));

        Assert.Contains(exception.Errors, error => error.Contains("name", StringComparison.OrdinalIgnoreCase));
        Assert.Empty(await _service.ListAsync());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    [InlineData(99)]
    public async Task CreateAsync_WithUndefinedStatus_ThrowsAndSavesNothing(int statusValue)
    {
        var exception = await Assert.ThrowsAsync<ServiceValidationException>(
            () => _service.CreateAsync(new ProjectInput("Tracker", Status: (ProjectStatus)statusValue)));

        Assert.Contains(exception.Errors, error => error.Contains("status", StringComparison.OrdinalIgnoreCase));
        Assert.Empty(await _service.ListAsync());
    }

    [Fact]
    public async Task CreateAsync_WhenProposedEndDateIsBeforeStartDate_ThrowsAndSavesNothing()
    {
        var exception = await Assert.ThrowsAsync<ServiceValidationException>(
            () => _service.CreateAsync(new ProjectInput(
                "Tracker",
                StartDate: new DateOnly(2027, 1, 15),
                ProposedEndDate: new DateOnly(2027, 1, 14))));

        Assert.Contains(exception.Errors, error => error.Contains("Proposed end date", StringComparison.Ordinal));
        Assert.Empty(await _service.ListAsync());
    }

    [Fact]
    public async Task CreateAsync_WhenProposedEndDateEqualsStartDate_IsAllowed()
    {
        var date = new DateOnly(2027, 1, 15);

        var created = await _service.CreateAsync(new ProjectInput(
            "Tracker",
            StartDate: date,
            ProposedEndDate: date));

        Assert.Equal(date, created.StartDate);
        Assert.Equal(date, created.ProposedEndDate);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task CreateAsync_WithOnlyOneDate_IsAllowed(bool includeStartDate, bool includeEndDate)
    {
        DateOnly? startDate = includeStartDate ? new DateOnly(2027, 1, 1) : null;
        DateOnly? proposedEndDate = includeEndDate ? new DateOnly(2027, 1, 15) : null;

        var created = await _service.CreateAsync(new ProjectInput(
            "Tracker",
            StartDate: startDate,
            ProposedEndDate: proposedEndDate));

        Assert.Equal(startDate, created.StartDate);
        Assert.Equal(proposedEndDate, created.ProposedEndDate);
    }

    [Fact]
    public async Task CreateAsync_WithMultipleInvalidValues_ReturnsAllErrorsAndSavesNothing()
    {
        var exception = await Assert.ThrowsAsync<ServiceValidationException>(
            () => _service.CreateAsync(new ProjectInput(
                "   ",
                Status: (ProjectStatus)42,
                StartDate: new DateOnly(2027, 2, 1),
                ProposedEndDate: new DateOnly(2027, 1, 31))));

        Assert.Equal(3, exception.Errors.Count);
        Assert.Empty(await _service.ListAsync());
    }

    [Fact]
    public async Task UpdateAsync_ChangesEditableFieldsAndPreservesCreatedAt()
    {
        var created = await _service.CreateAsync(new ProjectInput(
            "Tracker",
            "Original description",
            ProjectStatus.NotStarted,
            new DateOnly(2026, 12, 30),
            new DateOnly(2027, 1, 15)));

        var updatedTime = InitialTime.AddHours(3);
        _timeProvider.UtcNow = updatedTime;

        var updated = await _service.UpdateAsync(created.Id, new ProjectInput(
            "  Renamed tracker  ",
            "  Updated description  ",
            ProjectStatus.Paused,
            null,
            new DateOnly(2027, 2, 1)));

        Assert.Equal(created.Id, updated.Id);
        Assert.Equal("Renamed tracker", updated.Name);
        Assert.Equal("Updated description", updated.Description);
        Assert.Equal(ProjectStatus.Paused, updated.Status);
        Assert.Null(updated.StartDate);
        Assert.Equal(new DateOnly(2027, 2, 1), updated.ProposedEndDate);
        Assert.Equal(InitialTime, updated.CreatedAt);
        Assert.Equal(updatedTime, updated.UpdatedAt);

        var loaded = await _service.GetByIdAsync(created.Id);
        Assert.NotNull(loaded);
        Assert.Equal("Renamed tracker", loaded.Name);
        Assert.Equal("Updated description", loaded.Description);
        Assert.Equal(ProjectStatus.Paused, loaded.Status);
        Assert.Null(loaded.StartDate);
        Assert.Equal(new DateOnly(2027, 2, 1), loaded.ProposedEndDate);
        Assert.Equal(InitialTime, loaded.CreatedAt);
        Assert.Equal(updatedTime, loaded.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_WithInvalidInput_LeavesStoredProjectUnchanged()
    {
        var created = await _service.CreateAsync(new ProjectInput(
            "Tracker",
            "Original description",
            ProjectStatus.Ongoing,
            new DateOnly(2026, 12, 30),
            new DateOnly(2027, 1, 15)));

        var invalidInputs = new[]
        {
            new ProjectInput("   "),
            new ProjectInput("Renamed", Status: (ProjectStatus)42),
            new ProjectInput(
                "Renamed",
                StartDate: new DateOnly(2027, 2, 1),
                ProposedEndDate: new DateOnly(2027, 1, 31))
        };

        foreach (var invalidInput in invalidInputs)
        {
            await Assert.ThrowsAsync<ServiceValidationException>(
                () => _service.UpdateAsync(created.Id, invalidInput));
        }

        var loaded = await _service.GetByIdAsync(created.Id);
        Assert.NotNull(loaded);
        Assert.Equal("Tracker", loaded.Name);
        Assert.Equal("Original description", loaded.Description);
        Assert.Equal(ProjectStatus.Ongoing, loaded.Status);
        Assert.Equal(new DateOnly(2026, 12, 30), loaded.StartDate);
        Assert.Equal(new DateOnly(2027, 1, 15), loaded.ProposedEndDate);
        Assert.Equal(InitialTime, loaded.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_WhenProjectDoesNotExist_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<ServiceNotFoundException>(
            () => _service.UpdateAsync(999, new ProjectInput("Missing project")));
    }

    [Fact]
    public async Task UpdateAsync_WhenProjectDoesNotExistAndInputIsInvalid_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<ServiceNotFoundException>(
            () => _service.UpdateAsync(999, new ProjectInput("   ")));
    }

    [Fact]
    public async Task UpdateAsync_DateAndStatusChangesDriveEffectiveStatusThroughCalculator()
    {
        var today = new DateOnly(2026, 12, 29);
        var project = await _service.CreateAsync(new ProjectInput(
            "Tracker",
            Status: ProjectStatus.Ongoing,
            StartDate: today.AddDays(-5),
            ProposedEndDate: today.AddDays(-1)));

        async Task<EffectiveProjectStatus> UpdateAndGetEffectiveStatusAsync(ProjectInput input)
        {
            _timeProvider.UtcNow = _timeProvider.UtcNow.AddMinutes(1);
            await _service.UpdateAsync(project.Id, input);
            var loaded = await _service.GetByIdAsync(project.Id);
            Assert.NotNull(loaded);
            return ProjectStatusCalculator.GetEffectiveStatus(loaded, today);
        }

        var loaded = await _service.GetByIdAsync(project.Id);
        Assert.NotNull(loaded);
        Assert.Equal(EffectiveProjectStatus.Behind, ProjectStatusCalculator.GetEffectiveStatus(loaded, today));

        // Moving the end date from yesterday to today removes Behind; extending it keeps it removed.
        Assert.Equal(
            EffectiveProjectStatus.Ongoing,
            await UpdateAndGetEffectiveStatusAsync(new ProjectInput(
                "Tracker", Status: ProjectStatus.Ongoing, StartDate: today.AddDays(-5), ProposedEndDate: today)));
        Assert.Equal(
            EffectiveProjectStatus.Ongoing,
            await UpdateAndGetEffectiveStatusAsync(new ProjectInput(
                "Tracker", Status: ProjectStatus.Ongoing, StartDate: today.AddDays(-5), ProposedEndDate: today.AddDays(1))));

        // Paused and Done take precedence over a past end date; clearing the start date works.
        Assert.Equal(
            EffectiveProjectStatus.Paused,
            await UpdateAndGetEffectiveStatusAsync(new ProjectInput(
                "Tracker", Status: ProjectStatus.Paused, StartDate: null, ProposedEndDate: today.AddDays(-1))));
        var paused = await _service.GetByIdAsync(project.Id);
        Assert.NotNull(paused);
        Assert.Null(paused.StartDate);

        Assert.Equal(
            EffectiveProjectStatus.Done,
            await UpdateAndGetEffectiveStatusAsync(new ProjectInput(
                "Tracker", Status: ProjectStatus.Done, StartDate: null, ProposedEndDate: today.AddDays(-1))));

        // Returning to Not started with the past end date brings Behind back.
        Assert.Equal(
            EffectiveProjectStatus.Behind,
            await UpdateAndGetEffectiveStatusAsync(new ProjectInput(
                "Tracker", Status: ProjectStatus.NotStarted, StartDate: null, ProposedEndDate: today.AddDays(-1))));

        // Clearing the end date removes Behind and never brings it back on its own.
        Assert.Equal(
            EffectiveProjectStatus.Ongoing,
            await UpdateAndGetEffectiveStatusAsync(new ProjectInput(
                "Tracker", Status: ProjectStatus.Ongoing, StartDate: null, ProposedEndDate: null)));
        var cleared = await _service.GetByIdAsync(project.Id);
        Assert.NotNull(cleared);
        Assert.Null(cleared.StartDate);
        Assert.Null(cleared.ProposedEndDate);

        Assert.Equal(
            EffectiveProjectStatus.Behind,
            await UpdateAndGetEffectiveStatusAsync(new ProjectInput(
                "Tracker", Status: ProjectStatus.NotStarted, StartDate: null, ProposedEndDate: today.AddDays(-1))));
    }

    [Fact]
    public async Task GetByIdAsync_WhenProjectDoesNotExist_ReturnsNull()
    {
        Assert.Null(await _service.GetByIdAsync(999));
    }

    [Fact]
    public async Task ListAsync_ReturnsAllProjectsOrderedByName()
    {
        await _service.CreateAsync(new ProjectInput("Gamma"));
        await _service.CreateAsync(new ProjectInput("Alpha"));
        await _service.CreateAsync(new ProjectInput("Beta"));

        var projects = await _service.ListAsync();

        Assert.Equal(new[] { "Alpha", "Beta", "Gamma" }, projects.Select(project => project.Name));
    }

    [Fact]
    public async Task ListAsync_OrdersNamesCaseInsensitivelyThenById()
    {
        var lowerBeta = await _service.CreateAsync(new ProjectInput("beta"));
        var upperAlpha = await _service.CreateAsync(new ProjectInput("Alpha"));
        var lowerAlpha = await _service.CreateAsync(new ProjectInput("alpha"));
        var gamma = await _service.CreateAsync(new ProjectInput("Gamma"));

        var projects = await _service.ListAsync();

        Assert.Equal(
            new[] { upperAlpha.Id, lowerAlpha.Id, lowerBeta.Id, gamma.Id },
            projects.Select(project => project.Id));
    }

    [Fact]
    public async Task GetSummaryAsync_CountsPhasedAndUnphasedProjectTasksOnly()
    {
        var (projectId, otherProjectId) = await SeedProjectGraphAsync();

        var summary = await _service.GetSummaryAsync(projectId);

        Assert.NotNull(summary);
        Assert.Equal("Tracker", summary.Project.Name);
        Assert.Equal(2, summary.CompletedTaskCount);
        Assert.Equal(5, summary.TotalTaskCount);
        Assert.Equal(2, summary.Progress.CompletedCount);
        Assert.Equal(5, summary.Progress.TotalCount);
        Assert.True(summary.Progress.HasTasks);
        Assert.Equal(40, summary.Progress.Percent);

        var other = await _service.GetSummaryAsync(otherProjectId);
        Assert.NotNull(other);
        Assert.Equal(0, other.CompletedTaskCount);
        Assert.Equal(2, other.TotalTaskCount);
    }

    [Fact]
    public async Task GetSummaryAsync_ForProjectWithNoTasks_ReturnsEmptyProgress()
    {
        var created = await _service.CreateAsync(new ProjectInput("Empty project"));

        var summary = await _service.GetSummaryAsync(created.Id);

        Assert.NotNull(summary);
        Assert.Equal(0, summary.CompletedTaskCount);
        Assert.Equal(0, summary.TotalTaskCount);
        Assert.False(summary.Progress.HasTasks);
        Assert.Equal(0, summary.Progress.Percent);
    }

    [Fact]
    public async Task GetSummaryAsync_WhenProjectDoesNotExist_ReturnsNull()
    {
        Assert.Null(await _service.GetSummaryAsync(999));
    }

    [Fact]
    public async Task ListSummariesAsync_ReturnsEveryProjectWithOwnTaskCounts()
    {
        var (projectId, otherProjectId) = await SeedProjectGraphAsync();

        var summaries = await _service.ListSummariesAsync();

        Assert.Equal(2, summaries.Count);
        var tracker = Assert.Single(summaries, summary => summary.Project.Id == projectId);
        Assert.Equal(2, tracker.CompletedTaskCount);
        Assert.Equal(5, tracker.TotalTaskCount);
        var other = Assert.Single(summaries, summary => summary.Project.Id == otherProjectId);
        Assert.Equal(0, other.CompletedTaskCount);
        Assert.Equal(2, other.TotalTaskCount);

        // The two seeded independent tasks (one done) are excluded from both projects.
        Assert.Equal(7, summaries.Sum(summary => summary.TotalTaskCount));
        Assert.Equal(2, summaries.Sum(summary => summary.CompletedTaskCount));
    }

    [Fact]
    public async Task GetDeleteSummaryAsync_ForEmptyProject_ReturnsZeroCounts()
    {
        var project = await _service.CreateAsync(new ProjectInput("Empty project"));

        var summary = await _service.GetDeleteSummaryAsync(project.Id);

        Assert.NotNull(summary);
        Assert.Equal("Empty project", summary.Name);
        Assert.Equal(0, summary.PhaseCount);
        Assert.Equal(0, summary.TaskCount);
    }

    [Fact]
    public async Task GetDeleteSummaryAsync_CountsPhasesAndOwnedTasksOnlyOnce()
    {
        var (projectId, _) = await SeedProjectGraphAsync();

        var summary = await _service.GetDeleteSummaryAsync(projectId);

        Assert.NotNull(summary);
        Assert.Equal("Tracker", summary.Name);
        Assert.Equal(2, summary.PhaseCount);
        Assert.Equal(5, summary.TaskCount);
    }

    [Fact]
    public async Task DeleteAsync_RemovesProjectPhasesAndOwnedTasksOnly()
    {
        var (projectId, otherProjectId) = await SeedProjectGraphAsync();

        await _service.DeleteAsync(projectId);

        await using var db = _database.CreateContext();

        Assert.False(await db.Projects.AnyAsync(project => project.Id == projectId));
        Assert.False(await db.Phases.AnyAsync(phase => phase.ProjectId == projectId));
        Assert.False(await db.Tasks.AnyAsync(task => task.ProjectId == projectId));

        Assert.True(await db.Projects.AnyAsync(project => project.Id == otherProjectId));
        Assert.Equal(1, await db.Phases.CountAsync(phase => phase.ProjectId == otherProjectId));
        Assert.Equal(2, await db.Tasks.CountAsync(task => task.ProjectId == otherProjectId));

        var independentTasks = await db.Tasks
            .Where(task => task.ProjectId == null)
            .OrderBy(task => task.Title)
            .Select(task => new { task.Title, task.IsDone })
            .ToListAsync();

        Assert.Equal(2, independentTasks.Count);
        Assert.Equal("Independent done", independentTasks[0].Title);
        Assert.True(independentTasks[0].IsDone);
        Assert.Equal("Independent open", independentTasks[1].Title);
        Assert.False(independentTasks[1].IsDone);

        Assert.Null(await _service.GetDeleteSummaryAsync(projectId));
    }

    [Fact]
    public async Task GetDeleteSummaryAsync_ReflectsMovesAndDeletesAtConfirmationTime()
    {
        var phaseService = new PhaseService(_database.Factory, _timeProvider);
        var taskService = new TaskService(_database.Factory, _timeProvider);
        var projectA = await _service.CreateAsync(new ProjectInput("Project A"));
        var projectB = await _service.CreateAsync(new ProjectInput("Project B"));
        var phaseA = await phaseService.CreateAsync(projectA.Id, new PhaseInput("Build"));
        var phasedTask = await taskService.CreateAsync(new TaskInput(
            "Phased task",
            ProjectId: projectA.Id,
            PhaseId: phaseA.Id));
        await taskService.CreateAsync(new TaskInput("Unphased task", ProjectId: projectA.Id));
        await taskService.CreateAsync(new TaskInput("Independent task"));

        var before = await _service.GetDeleteSummaryAsync(projectA.Id);
        Assert.NotNull(before);
        Assert.Equal(1, before.PhaseCount);
        Assert.Equal(2, before.TaskCount);

        // Moving a project task to another project updates both projects' confirmation counts.
        await taskService.UpdateAsync(phasedTask.Id, new TaskInput(
            "Phased task",
            ProjectId: projectB.Id));
        var afterMove = await _service.GetDeleteSummaryAsync(projectA.Id);
        Assert.NotNull(afterMove);
        Assert.Equal(1, afterMove.PhaseCount);
        Assert.Equal(1, afterMove.TaskCount);

        var movedToB = await _service.GetDeleteSummaryAsync(projectB.Id);
        Assert.NotNull(movedToB);
        Assert.Equal(0, movedToB.PhaseCount);
        Assert.Equal(1, movedToB.TaskCount);

        // Deleting the empty phase and remaining task lowers project A's counts; the independent
        // task never appears in any project's confirmation.
        await phaseService.DeleteAsync(phaseA.Id);
        var afterPhaseDelete = await _service.GetDeleteSummaryAsync(projectA.Id);
        Assert.NotNull(afterPhaseDelete);
        Assert.Equal(0, afterPhaseDelete.PhaseCount);
        Assert.Equal(1, afterPhaseDelete.TaskCount);

        var unphased = Assert.Single(await taskService.ListByProjectAsync(projectA.Id));
        await taskService.DeleteAsync(unphased.Id);
        var afterTaskDelete = await _service.GetDeleteSummaryAsync(projectA.Id);
        Assert.NotNull(afterTaskDelete);
        Assert.Equal(0, afterTaskDelete.PhaseCount);
        Assert.Equal(0, afterTaskDelete.TaskCount);

        var independent = Assert.Single(await taskService.ListIndependentAsync());
        Assert.Equal("Independent task", independent.Title);
    }

    [Fact]
    public async Task GetDeleteSummaryAsync_WhenProjectDoesNotExist_ReturnsNull()
    {
        Assert.Null(await _service.GetDeleteSummaryAsync(999));
    }

    [Fact]
    public async Task DeleteAsync_WhenProjectDoesNotExist_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<ServiceNotFoundException>(() => _service.DeleteAsync(999));
    }

    private async Task<(int ProjectId, int OtherProjectId)> SeedProjectGraphAsync()
    {
        await using var db = _database.CreateContext();

        var project = new Project
        {
            Name = "Tracker",
            Status = ProjectStatus.Ongoing,
            CreatedAt = InitialTime,
            UpdatedAt = InitialTime
        };
        var otherProject = new Project
        {
            Name = "Other project",
            Status = ProjectStatus.NotStarted,
            CreatedAt = InitialTime,
            UpdatedAt = InitialTime
        };
        var buildPhase = new Phase
        {
            Project = project,
            Name = "Build",
            CreatedAt = InitialTime,
            UpdatedAt = InitialTime
        };
        var polishPhase = new Phase
        {
            Project = project,
            Name = "Polish",
            CreatedAt = InitialTime.AddMinutes(1),
            UpdatedAt = InitialTime.AddMinutes(1)
        };
        var otherPhase = new Phase
        {
            Project = otherProject,
            Name = "Other phase",
            CreatedAt = InitialTime,
            UpdatedAt = InitialTime
        };

        db.Projects.AddRange(project, otherProject);
        db.Phases.AddRange(buildPhase, polishPhase, otherPhase);
        db.Tasks.AddRange(
            CreateTask("Build one", project, buildPhase),
            CreateTask("Build two", project, buildPhase, isDone: true),
            CreateTask("Polish one", project, polishPhase),
            CreateTask("Unphased one", project),
            CreateTask("Unphased two", project, isDone: true),
            CreateTask("Independent open"),
            CreateTask("Independent done", isDone: true),
            CreateTask("Other phased", otherProject, otherPhase),
            CreateTask("Other unphased", otherProject));

        await db.SaveChangesAsync();

        return (project.Id, otherProject.Id);
    }

    private static TaskItem CreateTask(
        string title,
        Project? project = null,
        Phase? phase = null,
        bool isDone = false)
    {
        return new TaskItem
        {
            Title = title,
            Project = project,
            Phase = phase,
            IsDone = isDone,
            CreatedAt = InitialTime,
            UpdatedAt = InitialTime
        };
    }
}
