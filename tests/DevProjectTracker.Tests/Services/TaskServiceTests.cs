using DevProjectTracker.Domain;
using DevProjectTracker.Services;
using DevProjectTracker.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace DevProjectTracker.Tests.Services;

public sealed class TaskServiceTests : IDisposable
{
    private static readonly DateTimeOffset InitialTime = new(2026, 12, 29, 12, 0, 0, TimeSpan.Zero);

    private readonly SqliteTestDatabase _database = new();
    private readonly FakeTimeProvider _timeProvider = new(InitialTime);
    private readonly ProjectService _projectService;
    private readonly PhaseService _phaseService;
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _projectService = new ProjectService(_database.Factory, _timeProvider);
        _phaseService = new PhaseService(_database.Factory, _timeProvider);
        _service = new TaskService(_database.Factory, _timeProvider);
    }

    public void Dispose()
    {
        _database.Dispose();
    }

    [Fact]
    public async Task CreateAsync_WithTitleOnly_AppliesDefaultsAndTrims()
    {
        var created = await _service.CreateAsync(new TaskInput("  Buy milk  ", "   "));

        Assert.True(created.Id > 0);
        Assert.Equal("Buy milk", created.Title);
        Assert.Null(created.Notes);
        Assert.Null(created.ProjectId);
        Assert.Null(created.PhaseId);
        Assert.Null(created.DueDate);
        Assert.Equal(TaskPriority.None, created.Priority);
        Assert.False(created.IsDone);
        Assert.Equal(InitialTime, created.CreatedAt);
        Assert.Equal(InitialTime, created.UpdatedAt);

        var loaded = await _service.GetByIdAsync(created.Id);
        Assert.NotNull(loaded);
        Assert.Equal("Buy milk", loaded.Title);
        Assert.Null(loaded.Notes);
        Assert.Null(loaded.ProjectId);
        Assert.Null(loaded.PhaseId);
    }

    [Fact]
    public async Task CreateAsync_SavesAllFieldsTrimmed()
    {
        var project = await _projectService.CreateAsync(new ProjectInput("Tracker"));
        var phase = await _phaseService.CreateAsync(project.Id, new PhaseInput("Build"));

        var created = await _service.CreateAsync(new TaskInput(
            "  Write tests  ",
            "  Cover invariants.\nSecond line.  ",
            project.Id,
            phase.Id,
            new DateOnly(2027, 1, 5),
            TaskPriority.High,
            IsDone: true));

        var loaded = await _service.GetByIdAsync(created.Id);

        Assert.NotNull(loaded);
        Assert.Equal("Write tests", loaded.Title);
        Assert.Equal("Cover invariants.\nSecond line.", loaded.Notes);
        Assert.Equal(project.Id, loaded.ProjectId);
        Assert.Equal(phase.Id, loaded.PhaseId);
        Assert.Equal(new DateOnly(2027, 1, 5), loaded.DueDate);
        Assert.Equal(TaskPriority.High, loaded.Priority);
        Assert.True(loaded.IsDone);
        Assert.Equal(InitialTime, loaded.CreatedAt);
        Assert.Equal(InitialTime, loaded.UpdatedAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public async Task CreateAsync_WithBlankTitle_ThrowsAndSavesNothing(string title)
    {
        var exception = await Assert.ThrowsAsync<ServiceValidationException>(
            () => _service.CreateAsync(new TaskInput(title)));

        Assert.Contains(exception.Errors, error => error.Contains("title", StringComparison.OrdinalIgnoreCase));
        await AssertNoTasksAsync();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    [InlineData(99)]
    public async Task CreateAsync_WithUndefinedPriority_ThrowsAndSavesNothing(int priorityValue)
    {
        var exception = await Assert.ThrowsAsync<ServiceValidationException>(
            () => _service.CreateAsync(new TaskInput("Task", Priority: (TaskPriority)priorityValue)));

        Assert.Contains(exception.Errors, error => error.Contains("priority", StringComparison.OrdinalIgnoreCase));
        await AssertNoTasksAsync();
    }

    [Fact]
    public async Task CreateAsync_WithMultipleInvalidFields_ReturnsAllErrorsAndSavesNothing()
    {
        var exception = await Assert.ThrowsAsync<ServiceValidationException>(
            () => _service.CreateAsync(new TaskInput(
                "   ",
                Priority: (TaskPriority)42,
                PhaseId: 1)));

        Assert.Equal(3, exception.Errors.Count);
        await AssertNoTasksAsync();
    }

    [Fact]
    public async Task CreateAsync_WithMissingProject_ThrowsAndSavesNothing()
    {
        var exception = await Assert.ThrowsAsync<ServiceValidationException>(
            () => _service.CreateAsync(new TaskInput("Task", ProjectId: 999)));

        Assert.Contains(exception.Errors, error => error.Contains("project", StringComparison.OrdinalIgnoreCase));
        await AssertNoTasksAsync();
    }

    [Fact]
    public async Task CreateAsync_WithMissingPhase_ThrowsAndSavesNothing()
    {
        var project = await _projectService.CreateAsync(new ProjectInput("Tracker"));

        var exception = await Assert.ThrowsAsync<ServiceValidationException>(
            () => _service.CreateAsync(new TaskInput("Task", ProjectId: project.Id, PhaseId: 999)));

        Assert.Contains(exception.Errors, error => error.Contains("phase", StringComparison.OrdinalIgnoreCase));
        await AssertNoTasksAsync();
    }

    [Fact]
    public async Task CreateAsync_WithPhaseWithoutProject_ThrowsAndSavesNothing()
    {
        var project = await _projectService.CreateAsync(new ProjectInput("Tracker"));
        var phase = await _phaseService.CreateAsync(project.Id, new PhaseInput("Build"));

        var exception = await Assert.ThrowsAsync<ServiceValidationException>(
            () => _service.CreateAsync(new TaskInput("Task", PhaseId: phase.Id)));

        Assert.Contains(exception.Errors, error => error.Contains("phase", StringComparison.OrdinalIgnoreCase));
        await AssertNoTasksAsync();
    }

    [Fact]
    public async Task CreateAsync_WithPhaseFromAnotherProject_ThrowsAndSavesNothing()
    {
        var projectA = await _projectService.CreateAsync(new ProjectInput("Project A"));
        var projectB = await _projectService.CreateAsync(new ProjectInput("Project B"));
        var phaseB = await _phaseService.CreateAsync(projectB.Id, new PhaseInput("Phase B"));

        var exception = await Assert.ThrowsAsync<ServiceValidationException>(
            () => _service.CreateAsync(new TaskInput("Task", ProjectId: projectA.Id, PhaseId: phaseB.Id)));

        Assert.Contains(
            exception.Errors,
            error => error.Contains("does not belong", StringComparison.OrdinalIgnoreCase));
        await AssertNoTasksAsync();
    }

    [Fact]
    public async Task UpdateAsync_ChangesEditableFieldsAndPreservesCreatedAt()
    {
        var project = await _projectService.CreateAsync(new ProjectInput("Tracker"));
        var phase = await _phaseService.CreateAsync(project.Id, new PhaseInput("Build"));
        var created = await _service.CreateAsync(new TaskInput("Original", "Original notes"));

        var updatedTime = InitialTime.AddHours(2);
        _timeProvider.UtcNow = updatedTime;

        var updated = await _service.UpdateAsync(created.Id, new TaskInput(
            "  Updated title  ",
            "  Updated notes  ",
            project.Id,
            phase.Id,
            new DateOnly(2027, 1, 10),
            TaskPriority.Medium,
            IsDone: true));

        Assert.Equal(created.Id, updated.Id);
        Assert.Equal("Updated title", updated.Title);
        Assert.Equal("Updated notes", updated.Notes);
        Assert.Equal(project.Id, updated.ProjectId);
        Assert.Equal(phase.Id, updated.PhaseId);
        Assert.Equal(new DateOnly(2027, 1, 10), updated.DueDate);
        Assert.Equal(TaskPriority.Medium, updated.Priority);
        Assert.True(updated.IsDone);
        Assert.Equal(InitialTime, updated.CreatedAt);
        Assert.Equal(updatedTime, updated.UpdatedAt);

        var loaded = await _service.GetByIdAsync(created.Id);
        Assert.NotNull(loaded);
        Assert.Equal("Updated title", loaded.Title);
        Assert.Equal("Updated notes", loaded.Notes);
        Assert.Equal(project.Id, loaded.ProjectId);
        Assert.Equal(phase.Id, loaded.PhaseId);
    }

    [Fact]
    public async Task UpdateAsync_MovesTaskBetweenPlacementsAndClearsOldPhase()
    {
        var projectA = await _projectService.CreateAsync(new ProjectInput("Project A"));
        var phaseA1 = await _phaseService.CreateAsync(projectA.Id, new PhaseInput("Phase A1"));
        var phaseA2 = await _phaseService.CreateAsync(projectA.Id, new PhaseInput("Phase A2"));
        var projectB = await _projectService.CreateAsync(new ProjectInput("Project B"));
        var phaseB1 = await _phaseService.CreateAsync(projectB.Id, new PhaseInput("Phase B1"));

        var task = await _service.CreateAsync(new TaskInput(
            "Movable task",
            ProjectId: projectA.Id,
            PhaseId: phaseA1.Id));

        // Phase to another phase of the same project.
        var moved = await _service.UpdateAsync(task.Id, new TaskInput(
            "Movable task",
            ProjectId: projectA.Id,
            PhaseId: phaseA2.Id));
        Assert.Equal(projectA.Id, moved.ProjectId);
        Assert.Equal(phaseA2.Id, moved.PhaseId);

        // Phase to unphased within the same project.
        moved = await _service.UpdateAsync(task.Id, new TaskInput(
            "Movable task",
            ProjectId: projectA.Id,
            PhaseId: null));
        Assert.Equal(projectA.Id, moved.ProjectId);
        Assert.Null(moved.PhaseId);

        // Back into a phase, then change project with no phase supplied: the old phase is cleared.
        moved = await _service.UpdateAsync(task.Id, new TaskInput(
            "Movable task",
            ProjectId: projectA.Id,
            PhaseId: phaseA1.Id));
        Assert.Equal(phaseA1.Id, moved.PhaseId);

        moved = await _service.UpdateAsync(task.Id, new TaskInput(
            "Movable task",
            ProjectId: projectB.Id,
            PhaseId: null));
        Assert.Equal(projectB.Id, moved.ProjectId);
        Assert.Null(moved.PhaseId);

        // Unphased project task to a phase of the new project.
        moved = await _service.UpdateAsync(task.Id, new TaskInput(
            "Movable task",
            ProjectId: projectB.Id,
            PhaseId: phaseB1.Id));
        Assert.Equal(projectB.Id, moved.ProjectId);
        Assert.Equal(phaseB1.Id, moved.PhaseId);

        // Project task to independent: project and phase are both cleared.
        moved = await _service.UpdateAsync(task.Id, new TaskInput(
            "Movable task",
            ProjectId: null,
            PhaseId: null));
        Assert.Null(moved.ProjectId);
        Assert.Null(moved.PhaseId);
        Assert.Equal(InitialTime, moved.CreatedAt);

        var loaded = await _service.GetByIdAsync(task.Id);
        Assert.NotNull(loaded);
        Assert.Null(loaded.ProjectId);
        Assert.Null(loaded.PhaseId);
    }

    [Fact]
    public async Task UpdateAsync_WhenProjectChangesWithOldPhase_RejectsAndLeavesTaskUnchanged()
    {
        var projectA = await _projectService.CreateAsync(new ProjectInput("Project A"));
        var phaseA = await _phaseService.CreateAsync(projectA.Id, new PhaseInput("Phase A"));
        var projectB = await _projectService.CreateAsync(new ProjectInput("Project B"));

        var task = await _service.CreateAsync(new TaskInput(
            "Original title",
            "Original notes",
            projectA.Id,
            phaseA.Id,
            new DateOnly(2027, 1, 5),
            TaskPriority.High));

        var mismatch = await Assert.ThrowsAsync<ServiceValidationException>(
            () => _service.UpdateAsync(task.Id, new TaskInput(
                "Changed title",
                ProjectId: projectB.Id,
                PhaseId: phaseA.Id)));
        Assert.Contains(
            mismatch.Errors,
            error => error.Contains("does not belong", StringComparison.OrdinalIgnoreCase));

        var clearedProjectWithPhase = await Assert.ThrowsAsync<ServiceValidationException>(
            () => _service.UpdateAsync(task.Id, new TaskInput(
                "Changed title",
                ProjectId: null,
                PhaseId: phaseA.Id)));
        Assert.Contains(
            clearedProjectWithPhase.Errors,
            error => error.Contains("project", StringComparison.OrdinalIgnoreCase));

        var loaded = await _service.GetByIdAsync(task.Id);
        Assert.NotNull(loaded);
        Assert.Equal("Original title", loaded.Title);
        Assert.Equal("Original notes", loaded.Notes);
        Assert.Equal(projectA.Id, loaded.ProjectId);
        Assert.Equal(phaseA.Id, loaded.PhaseId);
        Assert.Equal(new DateOnly(2027, 1, 5), loaded.DueDate);
        Assert.Equal(TaskPriority.High, loaded.Priority);
        Assert.Equal(InitialTime, loaded.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_WithInvalidInput_LeavesStoredTaskUnchanged()
    {
        var task = await _service.CreateAsync(new TaskInput("Original", "Keep me"));

        var invalidInputs = new[]
        {
            new TaskInput("   "),
            new TaskInput("Renamed", Priority: (TaskPriority)42),
            new TaskInput("Renamed", ProjectId: 999)
        };

        foreach (var invalidInput in invalidInputs)
        {
            await Assert.ThrowsAsync<ServiceValidationException>(
                () => _service.UpdateAsync(task.Id, invalidInput));
        }

        var loaded = await _service.GetByIdAsync(task.Id);
        Assert.NotNull(loaded);
        Assert.Equal("Original", loaded.Title);
        Assert.Equal("Keep me", loaded.Notes);
        Assert.Null(loaded.ProjectId);
        Assert.Null(loaded.PhaseId);
        Assert.Equal(InitialTime, loaded.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_NormalizesWhitespaceNotesToNull()
    {
        var task = await _service.CreateAsync(new TaskInput("Task", "Some notes"));

        var updated = await _service.UpdateAsync(task.Id, new TaskInput("Task", "   "));

        Assert.Null(updated.Notes);
        var loaded = await _service.GetByIdAsync(task.Id);
        Assert.NotNull(loaded);
        Assert.Null(loaded.Notes);
    }

    [Fact]
    public async Task UpdateAsync_WhenTaskDoesNotExist_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<ServiceNotFoundException>(
            () => _service.UpdateAsync(999, new TaskInput("Missing task")));
    }

    [Fact]
    public async Task UpdateAsync_WhenTaskDoesNotExistAndInputIsInvalid_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<ServiceNotFoundException>(
            () => _service.UpdateAsync(999, new TaskInput("   ")));
    }

    [Fact]
    public async Task UpdateAsync_WithMissingPhase_ThrowsAndLeavesTaskUnchanged()
    {
        var project = await _projectService.CreateAsync(new ProjectInput("Tracker"));
        var task = await _service.CreateAsync(new TaskInput("Original", "Keep me"));

        var exception = await Assert.ThrowsAsync<ServiceValidationException>(
            () => _service.UpdateAsync(task.Id, new TaskInput(
                "Changed",
                ProjectId: project.Id,
                PhaseId: 999)));

        Assert.Contains(exception.Errors, error => error.Contains("phase", StringComparison.OrdinalIgnoreCase));
        var loaded = await _service.GetByIdAsync(task.Id);
        Assert.NotNull(loaded);
        Assert.Equal("Original", loaded.Title);
        Assert.Equal("Keep me", loaded.Notes);
        Assert.Null(loaded.ProjectId);
        Assert.Null(loaded.PhaseId);
        Assert.Equal(InitialTime, loaded.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_WhenPhaseWasDeletedCascadingTask_ThrowsNotFound()
    {
        var project = await _projectService.CreateAsync(new ProjectInput("Tracker"));
        var phase = await _phaseService.CreateAsync(project.Id, new PhaseInput("Build"));
        var task = await _service.CreateAsync(new TaskInput(
            "Phased task",
            ProjectId: project.Id,
            PhaseId: phase.Id));

        await _phaseService.DeleteAsync(phase.Id);

        await Assert.ThrowsAsync<ServiceNotFoundException>(
            () => _service.UpdateAsync(task.Id, new TaskInput(
                "Stale edit",
                ProjectId: project.Id,
                PhaseId: phase.Id)));
        await AssertNoTasksAsync();
    }

    [Fact]
    public async Task SetDoneAsync_UpdatesDoneStateAndTimestamp()
    {
        var task = await _service.CreateAsync(new TaskInput("Toggle me"));

        var completedTime = InitialTime.AddMinutes(5);
        _timeProvider.UtcNow = completedTime;

        var completed = await _service.SetDoneAsync(task.Id, true);

        Assert.True(completed.IsDone);
        Assert.Equal("Toggle me", completed.Title);
        Assert.Equal(InitialTime, completed.CreatedAt);
        Assert.Equal(completedTime, completed.UpdatedAt);

        var reopenedTime = InitialTime.AddMinutes(10);
        _timeProvider.UtcNow = reopenedTime;

        var reopened = await _service.SetDoneAsync(task.Id, false);

        Assert.False(reopened.IsDone);
        Assert.Equal(InitialTime, reopened.CreatedAt);
        Assert.Equal(reopenedTime, reopened.UpdatedAt);

        var loaded = await _service.GetByIdAsync(task.Id);
        Assert.NotNull(loaded);
        Assert.False(loaded.IsDone);
        Assert.Equal(reopenedTime, loaded.UpdatedAt);
    }

    [Fact]
    public async Task SetDoneAsync_WhenTaskDoesNotExist_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<ServiceNotFoundException>(() => _service.SetDoneAsync(999, true));
    }

    [Fact]
    public async Task GetByIdAsync_WhenTaskDoesNotExist_ReturnsNull()
    {
        Assert.Null(await _service.GetByIdAsync(999));
    }

    [Fact]
    public async Task ListByProjectAsync_OrdersOpenTasksThenCompletedByDueDateCreationAndId()
    {
        var project = await _projectService.CreateAsync(new ProjectInput("Tracker"));
        var otherProject = await _projectService.CreateAsync(new ProjectInput("Other project"));

        var dueSoon = new DateOnly(2027, 1, 5);
        var dueMid = new DateOnly(2027, 1, 10);
        var dueLater = new DateOnly(2027, 1, 15);

        var t0 = InitialTime;
        var t1 = InitialTime.AddMinutes(10);
        var t2 = InitialTime.AddMinutes(20);
        var t3 = InitialTime.AddMinutes(30);

        async Task<TaskItem> AddAsync(
            int? projectId,
            string title,
            DateOnly? dueDate = null,
            bool isDone = false)
        {
            return await _service.CreateAsync(new TaskInput(
                title,
                ProjectId: projectId,
                DueDate: dueDate,
                IsDone: isDone));
        }

        _timeProvider.UtcNow = t0;
        await AddAsync(project.Id, "Open no due early");
        await AddAsync(project.Id, "Open no due same time");
        await AddAsync(project.Id, "Open due later", dueLater);

        _timeProvider.UtcNow = t1;
        await AddAsync(project.Id, "Open due soon first", dueSoon);
        await AddAsync(project.Id, "Open due soon second", dueSoon);

        _timeProvider.UtcNow = t2;
        await AddAsync(project.Id, "Open due mid", dueMid);
        await AddAsync(project.Id, "Completed no due early", isDone: true);

        _timeProvider.UtcNow = t3;
        await AddAsync(project.Id, "Completed due soon", dueSoon, isDone: true);
        await AddAsync(project.Id, "Completed no due late one", isDone: true);
        await AddAsync(project.Id, "Completed no due late two", isDone: true);
        await AddAsync(otherProject.Id, "Other project task", dueSoon);
        await AddAsync(null, "Independent task", dueSoon);

        var tasks = await _service.ListByProjectAsync(project.Id);

        Assert.Equal(
            new[]
            {
                "Open due soon first",
                "Open due soon second",
                "Open due mid",
                "Open due later",
                "Open no due early",
                "Open no due same time",
                "Completed due soon",
                "Completed no due early",
                "Completed no due late one",
                "Completed no due late two"
            },
            tasks.Select(task => task.Title));
        Assert.Equal(6, tasks.Count(task => !task.IsDone));
        Assert.Equal(4, tasks.Count(task => task.IsDone));
    }

    [Fact]
    public async Task ListByProjectAsync_WhenProjectHasNoTasks_ReturnsEmpty()
    {
        Assert.Empty(await _service.ListByProjectAsync(999));
    }

    [Fact]
    public async Task GetDeleteSummaryAsync_ReturnsCurrentTaskTitle()
    {
        var task = await _service.CreateAsync(new TaskInput("  Write tests  "));

        var summary = await _service.GetDeleteSummaryAsync(task.Id);

        Assert.NotNull(summary);
        Assert.Equal("Write tests", summary.Title);

        await _service.UpdateAsync(task.Id, new TaskInput("Write more tests"));

        summary = await _service.GetDeleteSummaryAsync(task.Id);
        Assert.NotNull(summary);
        Assert.Equal("Write more tests", summary.Title);

        await _service.DeleteAsync(task.Id);

        Assert.Null(await _service.GetDeleteSummaryAsync(task.Id));
        Assert.Null(await _service.GetDeleteSummaryAsync(999));
    }

    [Fact]
    public async Task DeleteAsync_RemovesOnlyTheTask()
    {
        var projectA = await _projectService.CreateAsync(new ProjectInput("Project A"));
        var phaseA = await _phaseService.CreateAsync(projectA.Id, new PhaseInput("Phase A"));
        var projectB = await _projectService.CreateAsync(new ProjectInput("Project B"));
        var phaseB = await _phaseService.CreateAsync(projectB.Id, new PhaseInput("Phase B"));

        var phasedA = await _service.CreateAsync(new TaskInput(
            "A phased",
            ProjectId: projectA.Id,
            PhaseId: phaseA.Id));
        var unphasedA = await _service.CreateAsync(new TaskInput("A unphased", ProjectId: projectA.Id));
        var phasedB = await _service.CreateAsync(new TaskInput(
            "B phased",
            ProjectId: projectB.Id,
            PhaseId: phaseB.Id));
        var independent = await _service.CreateAsync(new TaskInput("Independent"));

        await _service.DeleteAsync(phasedA.Id);

        await using var db = _database.CreateContext();
        Assert.False(await db.Tasks.AnyAsync(task => task.Id == phasedA.Id));
        Assert.True(await db.Tasks.AnyAsync(task => task.Id == unphasedA.Id));
        Assert.True(await db.Tasks.AnyAsync(task => task.Id == phasedB.Id));
        Assert.True(await db.Tasks.AnyAsync(task => task.Id == independent.Id));
        Assert.True(await db.Phases.AnyAsync(phase => phase.Id == phaseA.Id));
        Assert.True(await db.Projects.AnyAsync(project => project.Id == projectA.Id));
    }

    [Fact]
    public async Task DeleteAsync_WhenTaskDoesNotExist_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<ServiceNotFoundException>(() => _service.DeleteAsync(999));
    }

    [Fact]
    public async Task TaskMutations_UpdateProjectProgressIncludingPhasedAndUnphasedAndExcludingIndependent()
    {
        var projectA = await _projectService.CreateAsync(new ProjectInput("Project A"));
        var phaseA = await _phaseService.CreateAsync(projectA.Id, new PhaseInput("Build"));
        var projectB = await _projectService.CreateAsync(new ProjectInput("Project B"));
        var phaseB = await _phaseService.CreateAsync(projectB.Id, new PhaseInput("Build"));

        var emptySummary = await _projectService.GetSummaryAsync(projectA.Id);
        Assert.NotNull(emptySummary);
        Assert.False(emptySummary.Progress.HasTasks);
        Assert.Equal(0, emptySummary.TotalTaskCount);

        var phased = await _service.CreateAsync(new TaskInput(
            "Phased task",
            ProjectId: projectA.Id,
            PhaseId: phaseA.Id));
        var unphased = await _service.CreateAsync(new TaskInput("Unphased task", ProjectId: projectA.Id));
        await _service.CreateAsync(new TaskInput("Independent done", IsDone: true));
        await _service.CreateAsync(new TaskInput("Independent open"));
        await _service.CreateAsync(new TaskInput(
            "Other project task",
            ProjectId: projectB.Id,
            PhaseId: phaseB.Id,
            IsDone: true));

        var summaryA = await _projectService.GetSummaryAsync(projectA.Id);
        Assert.NotNull(summaryA);
        Assert.Equal(0, summaryA.CompletedTaskCount);
        Assert.Equal(2, summaryA.TotalTaskCount);

        var summaryB = await _projectService.GetSummaryAsync(projectB.Id);
        Assert.NotNull(summaryB);
        Assert.Equal(1, summaryB.CompletedTaskCount);
        Assert.Equal(1, summaryB.TotalTaskCount);

        await _service.SetDoneAsync(unphased.Id, true);

        summaryA = await _projectService.GetSummaryAsync(projectA.Id);
        Assert.NotNull(summaryA);
        Assert.Equal(1, summaryA.CompletedTaskCount);
        Assert.Equal(2, summaryA.TotalTaskCount);
        Assert.Equal(50, summaryA.Progress.Percent);

        await _service.SetDoneAsync(phased.Id, true);

        summaryA = await _projectService.GetSummaryAsync(projectA.Id);
        Assert.NotNull(summaryA);
        Assert.Equal(2, summaryA.CompletedTaskCount);
        Assert.Equal(2, summaryA.TotalTaskCount);
        Assert.Equal(100, summaryA.Progress.Percent);

        // Move the unphased task to project B as a phase task.
        await _service.UpdateAsync(unphased.Id, new TaskInput(
            "Unphased task",
            ProjectId: projectB.Id,
            PhaseId: phaseB.Id,
            IsDone: true));

        summaryA = await _projectService.GetSummaryAsync(projectA.Id);
        summaryB = await _projectService.GetSummaryAsync(projectB.Id);
        Assert.NotNull(summaryA);
        Assert.NotNull(summaryB);
        Assert.Equal(1, summaryA.CompletedTaskCount);
        Assert.Equal(1, summaryA.TotalTaskCount);
        Assert.Equal(2, summaryB.CompletedTaskCount);
        Assert.Equal(2, summaryB.TotalTaskCount);

        // Move an independent task into project A; it now counts toward progress.
        var independent = await _service.CreateAsync(new TaskInput("Independent later moved", IsDone: true));
        await _service.UpdateAsync(independent.Id, new TaskInput(
            "Independent later moved",
            ProjectId: projectA.Id,
            IsDone: true));

        summaryA = await _projectService.GetSummaryAsync(projectA.Id);
        Assert.NotNull(summaryA);
        Assert.Equal(2, summaryA.CompletedTaskCount);
        Assert.Equal(2, summaryA.TotalTaskCount);

        // Deleting a project task lowers the project's counts again.
        await _service.DeleteAsync(independent.Id);

        summaryA = await _projectService.GetSummaryAsync(projectA.Id);
        Assert.NotNull(summaryA);
        Assert.Equal(1, summaryA.CompletedTaskCount);
        Assert.Equal(1, summaryA.TotalTaskCount);

        // The remaining phased task is still counted, and independent tasks remain excluded.
        await _service.DeleteAsync(phased.Id);

        summaryA = await _projectService.GetSummaryAsync(projectA.Id);
        Assert.NotNull(summaryA);
        Assert.Equal(0, summaryA.TotalTaskCount);
        Assert.False(summaryA.Progress.HasTasks);
    }

    [Fact]
    public async Task ListIndependentAsync_ReturnsOnlyIndependentTasksInListOrder()
    {
        var project = await _projectService.CreateAsync(new ProjectInput("Tracker"));
        var phase = await _phaseService.CreateAsync(project.Id, new PhaseInput("Build"));

        var dueSoon = new DateOnly(2027, 1, 5);
        var dueLater = new DateOnly(2027, 1, 10);
        var t0 = InitialTime;
        var t1 = InitialTime.AddMinutes(10);
        var t2 = InitialTime.AddMinutes(20);
        var t3 = InitialTime.AddMinutes(30);
        var t4 = InitialTime.AddMinutes(40);

        async Task<TaskItem> AddAsync(
            string title,
            int? projectId = null,
            int? phaseId = null,
            DateOnly? dueDate = null,
            bool isDone = false)
        {
            return await _service.CreateAsync(new TaskInput(
                title,
                ProjectId: projectId,
                PhaseId: phaseId,
                DueDate: dueDate,
                IsDone: isDone));
        }

        _timeProvider.UtcNow = t0;
        await AddAsync("Open no due early");
        await AddAsync("Project unphased", project.Id);
        await AddAsync("Project phased", project.Id, phase.Id);

        _timeProvider.UtcNow = t1;
        await AddAsync("Open due soon first", dueDate: dueSoon);
        await AddAsync("Open due soon second", dueDate: dueSoon);

        _timeProvider.UtcNow = t2;
        await AddAsync("Open due later", dueDate: dueLater);
        await AddAsync("Completed due soon", dueDate: dueSoon, isDone: true);

        _timeProvider.UtcNow = t3;
        await AddAsync("Completed no due early", isDone: true);
        await AddAsync("Other project task", project.Id);

        _timeProvider.UtcNow = t4;
        await AddAsync("Completed no due late", isDone: true);

        var tasks = await _service.ListIndependentAsync();

        Assert.Equal(
            new[]
            {
                "Open due soon first",
                "Open due soon second",
                "Open due later",
                "Open no due early",
                "Completed due soon",
                "Completed no due early",
                "Completed no due late"
            },
            tasks.Select(task => task.Title));
        Assert.All(tasks, task =>
        {
            Assert.Null(task.ProjectId);
            Assert.Null(task.PhaseId);
        });
    }

    [Fact]
    public async Task ListIndependentAsync_WhenOnlyProjectTasksExist_ReturnsEmpty()
    {
        var project = await _projectService.CreateAsync(new ProjectInput("Tracker"));
        await _service.CreateAsync(new TaskInput("Unphased", ProjectId: project.Id));

        Assert.Empty(await _service.ListIndependentAsync());
    }

    [Fact]
    public async Task QuickAddPlacement_CreatesIndependentUnphasedOrPhasedTaskWithDefaults()
    {
        var projectA = await _projectService.CreateAsync(new ProjectInput("Project A"));
        var phaseA = await _phaseService.CreateAsync(projectA.Id, new PhaseInput("Build"));
        var projectB = await _projectService.CreateAsync(new ProjectInput("Project B"));

        // Title-only quick-add: independent task.
        var independent = await _service.CreateAsync(new TaskInput("  Call plumber  "));
        Assert.Equal("Call plumber", independent.Title);
        Assert.Null(independent.ProjectId);
        Assert.Null(independent.PhaseId);
        Assert.False(independent.IsDone);
        Assert.Null(independent.Notes);
        Assert.Null(independent.DueDate);
        Assert.Equal(TaskPriority.None, independent.Priority);
        Assert.Equal(new[] { "Call plumber" }, (await _service.ListIndependentAsync()).Select(task => task.Title));
        Assert.Empty(await _service.ListByProjectAsync(projectA.Id));

        var emptySummary = await _projectService.GetSummaryAsync(projectA.Id);
        Assert.NotNull(emptySummary);
        Assert.Equal(0, emptySummary.TotalTaskCount);

        // Quick-add with project and no phase: unphased project task.
        var unphased = await _service.CreateAsync(new TaskInput("Draft README", ProjectId: projectA.Id));
        Assert.Equal(projectA.Id, unphased.ProjectId);
        Assert.Null(unphased.PhaseId);
        Assert.False(unphased.IsDone);
        Assert.Null(unphased.Notes);
        Assert.Null(unphased.DueDate);
        Assert.Equal(TaskPriority.None, unphased.Priority);

        // Quick-add with project and phase: phased project task.
        var phased = await _service.CreateAsync(new TaskInput(
            "Write tests",
            ProjectId: projectA.Id,
            PhaseId: phaseA.Id));
        Assert.Equal(projectA.Id, phased.ProjectId);
        Assert.Equal(phaseA.Id, phased.PhaseId);
        Assert.False(phased.IsDone);
        Assert.Null(phased.Notes);
        Assert.Null(phased.DueDate);
        Assert.Equal(TaskPriority.None, phased.Priority);

        Assert.Equal(
            new[] { "Draft README", "Write tests" },
            (await _service.ListByProjectAsync(projectA.Id)).Select(task => task.Title));
        Assert.Equal(new[] { "Call plumber" }, (await _service.ListIndependentAsync()).Select(task => task.Title));

        var summaryA = await _projectService.GetSummaryAsync(projectA.Id);
        var summaryB = await _projectService.GetSummaryAsync(projectB.Id);
        Assert.NotNull(summaryA);
        Assert.NotNull(summaryB);
        Assert.Equal(0, summaryA.CompletedTaskCount);
        Assert.Equal(2, summaryA.TotalTaskCount);
        Assert.Equal(0, summaryB.TotalTaskCount);

        // Completing the independent task does not affect project progress.
        await _service.SetDoneAsync(independent.Id, true);

        summaryA = await _projectService.GetSummaryAsync(projectA.Id);
        Assert.NotNull(summaryA);
        Assert.Equal(0, summaryA.CompletedTaskCount);
        Assert.Equal(2, summaryA.TotalTaskCount);
        Assert.Contains(
            await _service.ListIndependentAsync(),
            task => task.Id == independent.Id && task.IsDone);
    }

    [Fact]
    public async Task UpdateAsync_MovingIndependentTaskIntoProject_RemovesItFromIndependentListAndCountsForProgress()
    {
        var project = await _projectService.CreateAsync(new ProjectInput("Tracker"));
        var phase = await _phaseService.CreateAsync(project.Id, new PhaseInput("Build"));
        var task = await _service.CreateAsync(new TaskInput("Standalone"));
        await _service.SetDoneAsync(task.Id, true);

        await _service.UpdateAsync(task.Id, new TaskInput(
            "Standalone",
            ProjectId: project.Id,
            PhaseId: phase.Id,
            IsDone: true));

        Assert.Empty(await _service.ListIndependentAsync());
        var projectTasks = await _service.ListByProjectAsync(project.Id);
        var moved = Assert.Single(projectTasks);
        Assert.Equal(phase.Id, moved.PhaseId);
        Assert.True(moved.IsDone);

        var summary = await _projectService.GetSummaryAsync(project.Id);
        Assert.NotNull(summary);
        Assert.Equal(1, summary.CompletedTaskCount);
        Assert.Equal(1, summary.TotalTaskCount);
    }

    private async Task AssertNoTasksAsync()
    {
        await using var db = _database.CreateContext();
        Assert.Equal(0, await db.Tasks.CountAsync());
    }
}
