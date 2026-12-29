using DevProjectTracker.Domain;
using DevProjectTracker.Services;
using DevProjectTracker.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace DevProjectTracker.Tests.Services;

public sealed class PhaseServiceTests : IDisposable
{
    private static readonly DateTimeOffset InitialTime = new(2026, 12, 29, 12, 0, 0, TimeSpan.Zero);

    private readonly SqliteTestDatabase _database = new();
    private readonly FakeTimeProvider _timeProvider = new(InitialTime);
    private readonly ProjectService _projectService;
    private readonly PhaseService _service;

    public PhaseServiceTests()
    {
        _projectService = new ProjectService(_database.Factory, _timeProvider);
        _service = new PhaseService(_database.Factory, _timeProvider);
    }

    public void Dispose()
    {
        _database.Dispose();
    }

    [Fact]
    public async Task CreateAsync_TrimsNameAndSetsTimestamps()
    {
        var project = await _projectService.CreateAsync(new ProjectInput("Tracker"));

        var created = await _service.CreateAsync(project.Id, new PhaseInput("  Build  "));

        Assert.True(created.Id > 0);
        Assert.Equal(project.Id, created.ProjectId);
        Assert.Equal("Build", created.Name);
        Assert.Equal(InitialTime, created.CreatedAt);
        Assert.Equal(InitialTime, created.UpdatedAt);

        var loaded = await _service.GetByIdAsync(created.Id);
        Assert.NotNull(loaded);
        Assert.Equal("Build", loaded.Name);
        Assert.Equal(project.Id, loaded.ProjectId);
    }

    [Fact]
    public async Task CreateAsync_AllowsDuplicateNamesInTheSameProject()
    {
        var project = await _projectService.CreateAsync(new ProjectInput("Tracker"));

        var first = await _service.CreateAsync(project.Id, new PhaseInput("Build"));
        var second = await _service.CreateAsync(project.Id, new PhaseInput("Build"));

        Assert.NotEqual(first.Id, second.Id);
        var phases = await _service.ListByProjectAsync(project.Id);
        Assert.Equal(new[] { "Build", "Build" }, phases.Select(phase => phase.Name));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public async Task CreateAsync_WithBlankName_ThrowsAndSavesNothing(string name)
    {
        var project = await _projectService.CreateAsync(new ProjectInput("Tracker"));

        var exception = await Assert.ThrowsAsync<ServiceValidationException>(
            () => _service.CreateAsync(project.Id, new PhaseInput(name)));

        Assert.Contains(exception.Errors, error => error.Contains("name", StringComparison.OrdinalIgnoreCase));
        Assert.Empty(await _service.ListByProjectAsync(project.Id));
    }

    [Fact]
    public async Task CreateAsync_WhenProjectDoesNotExist_ThrowsNotFoundAndSavesNothing()
    {
        await Assert.ThrowsAsync<ServiceNotFoundException>(
            () => _service.CreateAsync(999, new PhaseInput("Build")));

        await using var db = _database.CreateContext();
        Assert.Equal(0, await db.Phases.CountAsync());
    }

    [Fact]
    public async Task CreateAsync_WhenProjectDoesNotExistAndNameIsBlank_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<ServiceNotFoundException>(
            () => _service.CreateAsync(999, new PhaseInput("   ")));

        await using var db = _database.CreateContext();
        Assert.Equal(0, await db.Phases.CountAsync());
    }

    [Fact]
    public async Task ListByProjectAsync_ReturnsOnlyProjectPhasesInCreationOrderThenId()
    {
        var project = await _projectService.CreateAsync(new ProjectInput("Tracker"));
        var otherProject = await _projectService.CreateAsync(new ProjectInput("Other"));

        _timeProvider.UtcNow = InitialTime.AddHours(1);
        var first = await _service.CreateAsync(project.Id, new PhaseInput("Created at one hour"));
        var second = await _service.CreateAsync(project.Id, new PhaseInput("Same time later id"));

        _timeProvider.UtcNow = InitialTime;
        var earliest = await _service.CreateAsync(project.Id, new PhaseInput("Earliest"));
        await _service.CreateAsync(otherProject.Id, new PhaseInput("Other project phase"));

        var phases = await _service.ListByProjectAsync(project.Id);

        Assert.Equal(
            new[] { earliest.Id, first.Id, second.Id },
            phases.Select(phase => phase.Id));
        Assert.Equal(
            new[] { "Earliest", "Created at one hour", "Same time later id" },
            phases.Select(phase => phase.Name));
    }

    [Fact]
    public async Task ListByProjectAsync_WhenProjectHasNoPhases_ReturnsEmpty()
    {
        var project = await _projectService.CreateAsync(new ProjectInput("Empty"));

        Assert.Empty(await _service.ListByProjectAsync(project.Id));
        Assert.Empty(await _service.ListByProjectAsync(999));
    }

    [Fact]
    public async Task UpdateAsync_RenamesPhaseAndPreservesCreationOrderAndCreatedAt()
    {
        var project = await _projectService.CreateAsync(new ProjectInput("Tracker"));
        var first = await _service.CreateAsync(project.Id, new PhaseInput("Build"));
        var second = await _service.CreateAsync(project.Id, new PhaseInput("Polish"));

        var updatedTime = InitialTime.AddHours(2);
        _timeProvider.UtcNow = updatedTime;

        var updated = await _service.UpdateAsync(first.Id, new PhaseInput("  Build and test  "));

        Assert.Equal(first.Id, updated.Id);
        Assert.Equal("Build and test", updated.Name);
        Assert.Equal(project.Id, updated.ProjectId);
        Assert.Equal(InitialTime, updated.CreatedAt);
        Assert.Equal(updatedTime, updated.UpdatedAt);

        var phases = await _service.ListByProjectAsync(project.Id);
        Assert.Equal(new[] { first.Id, second.Id }, phases.Select(phase => phase.Id));
        Assert.Equal(new[] { "Build and test", "Polish" }, phases.Select(phase => phase.Name));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public async Task UpdateAsync_WithBlankName_ThrowsAndLeavesPhaseUnchanged(string name)
    {
        var project = await _projectService.CreateAsync(new ProjectInput("Tracker"));
        var phase = await _service.CreateAsync(project.Id, new PhaseInput("Build"));

        await Assert.ThrowsAsync<ServiceValidationException>(
            () => _service.UpdateAsync(phase.Id, new PhaseInput(name)));

        var loaded = await _service.GetByIdAsync(phase.Id);
        Assert.NotNull(loaded);
        Assert.Equal("Build", loaded.Name);
        Assert.Equal(InitialTime, loaded.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_WhenPhaseDoesNotExist_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<ServiceNotFoundException>(
            () => _service.UpdateAsync(999, new PhaseInput("Renamed")));
    }

    [Fact]
    public async Task UpdateAsync_WhenPhaseDoesNotExistAndNameIsBlank_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<ServiceNotFoundException>(
            () => _service.UpdateAsync(999, new PhaseInput("   ")));
    }

    [Fact]
    public async Task GetDeleteSummaryAsync_ReturnsPhaseNameAndOnlyItsTaskCount()
    {
        var graph = await SeedGraphAsync();

        var phaseA1 = await _service.GetDeleteSummaryAsync(graph.PhaseA1Id);
        var emptyPhase = await _service.GetDeleteSummaryAsync(graph.PhaseEmptyId);
        var phaseB1 = await _service.GetDeleteSummaryAsync(graph.PhaseB1Id);

        Assert.NotNull(phaseA1);
        Assert.Equal("Phase A1", phaseA1.Name);
        Assert.Equal(2, phaseA1.TaskCount);

        Assert.NotNull(emptyPhase);
        Assert.Equal(0, emptyPhase.TaskCount);

        Assert.NotNull(phaseB1);
        Assert.Equal("Phase B1", phaseB1.Name);
        Assert.Equal(1, phaseB1.TaskCount);

        Assert.Null(await _service.GetDeleteSummaryAsync(999));
    }

    [Fact]
    public async Task DeleteAsync_RemovesPhaseAndItsTasksOnly()
    {
        var graph = await SeedGraphAsync();

        await _service.DeleteAsync(graph.PhaseA1Id);

        await using var db = _database.CreateContext();

        Assert.False(await db.Phases.AnyAsync(phase => phase.Id == graph.PhaseA1Id));
        Assert.Equal(0, await db.Tasks.CountAsync(task => task.PhaseId == graph.PhaseA1Id));

        // The project, its other phases and tasks, unphased project tasks, other projects, and
        // independent tasks are untouched.
        Assert.True(await db.Projects.AnyAsync(project => project.Id == graph.ProjectAId));
        Assert.True(await db.Phases.AnyAsync(phase => phase.Id == graph.PhaseA2Id));
        Assert.True(await db.Phases.AnyAsync(phase => phase.Id == graph.PhaseEmptyId));
        Assert.Equal(1, await db.Tasks.CountAsync(task => task.PhaseId == graph.PhaseA2Id));
        Assert.Equal(1, await db.Tasks.CountAsync(
            task => task.ProjectId == graph.ProjectAId && task.PhaseId == null));
        Assert.Equal(1, await db.Tasks.CountAsync(task => task.PhaseId == graph.PhaseB1Id));
        Assert.Equal(1, await db.Tasks.CountAsync(task => task.ProjectId == null && task.PhaseId == null));

        Assert.Null(await _service.GetDeleteSummaryAsync(graph.PhaseA1Id));
    }

    [Fact]
    public async Task DeleteAsync_WhenPhaseDoesNotExist_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<ServiceNotFoundException>(() => _service.DeleteAsync(999));
    }

    [Fact]
    public async Task DeleteAsync_EmptyPhaseRemovesOnlyThatPhase()
    {
        var graph = await SeedGraphAsync();

        await _service.DeleteAsync(graph.PhaseEmptyId);

        await using var db = _database.CreateContext();
        Assert.False(await db.Phases.AnyAsync(phase => phase.Id == graph.PhaseEmptyId));
        Assert.Equal(7, await db.Tasks.CountAsync());
        Assert.True(await db.Phases.AnyAsync(phase => phase.Id == graph.PhaseA1Id));
        Assert.True(await db.Phases.AnyAsync(phase => phase.Id == graph.PhaseA2Id));
        Assert.True(await db.Phases.AnyAsync(phase => phase.Id == graph.PhaseB1Id));
        Assert.True(await db.Projects.AnyAsync(project => project.Id == graph.ProjectAId));
    }

    [Fact]
    public async Task GetDeleteSummaryAsync_ReflectsTaskMovesInAndOutAtConfirmationTime()
    {
        var taskService = new TaskService(_database.Factory, _timeProvider);
        var project = await _projectService.CreateAsync(new ProjectInput("Tracker"));
        var phase = await _service.CreateAsync(project.Id, new PhaseInput("Build"));
        await taskService.CreateAsync(new TaskInput(
            "Stays in phase",
            ProjectId: project.Id,
            PhaseId: phase.Id));
        var unphased = await taskService.CreateAsync(new TaskInput(
            "Starts unphased",
            ProjectId: project.Id));
        var eligibleToMove = await taskService.CreateAsync(new TaskInput(
            "Move out",
            ProjectId: project.Id,
            PhaseId: phase.Id));

        var before = await _service.GetDeleteSummaryAsync(phase.Id);
        Assert.NotNull(before);
        Assert.Equal(2, before.TaskCount);

        // Moving a task to the unphased section lowers the phase confirmation count.
        await taskService.UpdateAsync(eligibleToMove.Id, new TaskInput(
            "Move out",
            ProjectId: project.Id,
            PhaseId: null));

        var afterMoveOut = await _service.GetDeleteSummaryAsync(phase.Id);
        Assert.NotNull(afterMoveOut);
        Assert.Equal(1, afterMoveOut.TaskCount);

        // Moving a task into the phase raises it again, while unphased tasks stay uncounted.
        await taskService.UpdateAsync(unphased.Id, new TaskInput(
            "Starts unphased",
            ProjectId: project.Id,
            PhaseId: phase.Id));

        var afterMoveIn = await _service.GetDeleteSummaryAsync(phase.Id);
        Assert.NotNull(afterMoveIn);
        Assert.Equal(2, afterMoveIn.TaskCount);
    }

    [Fact]
    public async Task DeleteAsync_RemovesPhaseTaskContributionFromProjectProgress()
    {
        var taskService = new TaskService(_database.Factory, _timeProvider);
        var project = await _projectService.CreateAsync(new ProjectInput("Tracker"));
        var phase = await _service.CreateAsync(project.Id, new PhaseInput("Build"));
        await taskService.CreateAsync(new TaskInput(
            "Phased done",
            ProjectId: project.Id,
            PhaseId: phase.Id,
            IsDone: true));
        await taskService.CreateAsync(new TaskInput("Unphased open", ProjectId: project.Id));
        await taskService.CreateAsync(new TaskInput("Independent done", IsDone: true));

        var before = await _projectService.GetSummaryAsync(project.Id);
        Assert.NotNull(before);
        Assert.Equal(1, before.CompletedTaskCount);
        Assert.Equal(2, before.TotalTaskCount);

        await _service.DeleteAsync(phase.Id);

        var after = await _projectService.GetSummaryAsync(project.Id);
        Assert.NotNull(after);
        Assert.Equal(0, after.CompletedTaskCount);
        Assert.Equal(1, after.TotalTaskCount);
        Assert.Equal(0, after.Progress.Percent);
    }

    private async Task<(int ProjectAId, int ProjectBId, int PhaseA1Id, int PhaseA2Id, int PhaseEmptyId, int PhaseB1Id)>
        SeedGraphAsync()
    {
        await using var db = _database.CreateContext();

        var projectA = new Project
        {
            Name = "Project A",
            Status = ProjectStatus.Ongoing,
            CreatedAt = InitialTime,
            UpdatedAt = InitialTime
        };
        var projectB = new Project
        {
            Name = "Project B",
            Status = ProjectStatus.NotStarted,
            CreatedAt = InitialTime,
            UpdatedAt = InitialTime
        };
        var phaseA1 = new Phase
        {
            Project = projectA,
            Name = "Phase A1",
            CreatedAt = InitialTime,
            UpdatedAt = InitialTime
        };
        var phaseA2 = new Phase
        {
            Project = projectA,
            Name = "Phase A2",
            CreatedAt = InitialTime.AddMinutes(1),
            UpdatedAt = InitialTime.AddMinutes(1)
        };
        var phaseEmpty = new Phase
        {
            Project = projectA,
            Name = "Phase Empty",
            CreatedAt = InitialTime.AddMinutes(2),
            UpdatedAt = InitialTime.AddMinutes(2)
        };
        var phaseB1 = new Phase
        {
            Project = projectB,
            Name = "Phase B1",
            CreatedAt = InitialTime,
            UpdatedAt = InitialTime
        };

        db.Projects.AddRange(projectA, projectB);
        db.Phases.AddRange(phaseA1, phaseA2, phaseEmpty, phaseB1);
        db.Tasks.AddRange(
            CreateTask("A1 task one", projectA, phaseA1),
            CreateTask("A1 task two", projectA, phaseA1),
            CreateTask("A2 task", projectA, phaseA2),
            CreateTask("A unphased", projectA),
            CreateTask("B1 task", projectB, phaseB1),
            CreateTask("B unphased", projectB),
            CreateTask("Independent"));

        await db.SaveChangesAsync();

        return (projectA.Id, projectB.Id, phaseA1.Id, phaseA2.Id, phaseEmpty.Id, phaseB1.Id);
    }

    private static TaskItem CreateTask(string title, Project? project = null, Phase? phase = null)
    {
        return new TaskItem
        {
            Title = title,
            Project = project,
            Phase = phase,
            CreatedAt = InitialTime,
            UpdatedAt = InitialTime
        };
    }
}
