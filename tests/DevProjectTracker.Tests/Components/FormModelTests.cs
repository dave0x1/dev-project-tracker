using System.ComponentModel.DataAnnotations;
using DevProjectTracker.Components.Phases;
using DevProjectTracker.Components.Projects;
using DevProjectTracker.Components.Tasks;
using DevProjectTracker.Domain;
using DevProjectTracker.Services.Models;

namespace DevProjectTracker.Tests.Components;

public sealed class ProjectFormModelTests
{
    [Fact]
    public void ForCreate_UsesTodayStartDateAndCreateDefaults()
    {
        var today = new DateOnly(2027, 1, 4);

        var model = ProjectFormModel.ForCreate(today);

        Assert.Equal(string.Empty, model.Name);
        Assert.Null(model.Description);
        Assert.Equal(ProjectStatus.NotStarted, model.Status);
        Assert.Equal(today, model.StartDate);
        Assert.Null(model.ProposedEndDate);
    }

    [Fact]
    public void ForEdit_CopiesAllEditableFields()
    {
        var project = new Project
        {
            Id = 7,
            Name = "Tracker",
            Description = "Description",
            Status = ProjectStatus.Paused,
            StartDate = new DateOnly(2027, 1, 1),
            ProposedEndDate = new DateOnly(2027, 1, 15)
        };

        var model = ProjectFormModel.ForEdit(project);

        Assert.Equal("Tracker", model.Name);
        Assert.Equal("Description", model.Description);
        Assert.Equal(ProjectStatus.Paused, model.Status);
        Assert.Equal(new DateOnly(2027, 1, 1), model.StartDate);
        Assert.Equal(new DateOnly(2027, 1, 15), model.ProposedEndDate);
        var input = model.ToInput();
        Assert.Equal(new ProjectInput(
            "Tracker",
            "Description",
            ProjectStatus.Paused,
            new DateOnly(2027, 1, 1),
            new DateOnly(2027, 1, 15)), input);
    }

    [Fact]
    public void Validate_WhenProposedEndDateIsBeforeStartDate_ReportsDateError()
    {
        var model = new ProjectFormModel
        {
            StartDate = new DateOnly(2027, 1, 15),
            ProposedEndDate = new DateOnly(2027, 1, 14)
        };

        var error = Assert.Single(model.Validate(new ValidationContext(model)));

        Assert.Contains("Proposed end date must be on or after the start date.", error.ErrorMessage);
        Assert.Contains(nameof(ProjectFormModel.ProposedEndDate), error.MemberNames);
    }

    [Fact]
    public void Validate_AllowsEqualDatesAndEitherDateAlone()
    {
        var date = new DateOnly(2027, 1, 15);
        ProjectFormModel[] validModels =
        [
            new() { StartDate = date, ProposedEndDate = date },
            new() { StartDate = date, ProposedEndDate = null },
            new() { StartDate = null, ProposedEndDate = date },
            new() { StartDate = null, ProposedEndDate = null }
        ];

        foreach (var model in validModels)
        {
            Assert.Empty(model.Validate(new ValidationContext(model)));
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void DataAnnotations_RejectBlankOrWhitespaceName(string name)
    {
        var model = new ProjectFormModel { Name = name };

        var results = ValidateAll(model);

        Assert.Contains(results, result => result.ErrorMessage == "Project name is required.");
    }

    private static List<ValidationResult> ValidateAll(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }
}

public sealed class PhaseFormModelTests
{
    [Fact]
    public void DefaultsAndForEdit_CopyOnlyName()
    {
        var empty = new PhaseFormModel();
        Assert.Equal(string.Empty, empty.Name);
        Assert.Equal(new PhaseInput(string.Empty), empty.ToInput());

        var phase = new Phase { Id = 3, ProjectId = 2, Name = "Build" };
        var edit = PhaseFormModel.ForEdit(phase);
        Assert.Equal("Build", edit.Name);
        Assert.Equal(new PhaseInput("Build"), edit.ToInput());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void DataAnnotations_RejectBlankOrWhitespaceName(string name)
    {
        var model = new PhaseFormModel { Name = name };
        var results = new List<ValidationResult>();

        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);

        Assert.Contains(results, result => result.ErrorMessage == "Phase name is required.");
    }
}

public sealed class TaskFormModelTests
{
    [Fact]
    public void ForCreate_UsesPlacementAndDefaults()
    {
        var model = TaskFormModel.ForCreate(projectId: 4, phaseId: 9);

        Assert.Equal(string.Empty, model.Title);
        Assert.Null(model.Notes);
        Assert.Equal(4, model.ProjectId);
        Assert.Equal(9, model.PhaseId);
        Assert.Null(model.DueDate);
        Assert.Equal(TaskPriority.None, model.Priority);
        Assert.False(model.IsDone);
    }

    [Fact]
    public void ForEdit_CopiesAllEditableFields()
    {
        var task = new TaskItem
        {
            Id = 5,
            ProjectId = 4,
            PhaseId = 9,
            Title = "Write tests",
            Notes = "Cover edge cases",
            DueDate = new DateOnly(2027, 1, 10),
            Priority = TaskPriority.High,
            IsDone = true
        };

        var model = TaskFormModel.ForEdit(task);

        Assert.Equal(new TaskInput(
            "Write tests",
            "Cover edge cases",
            4,
            9,
            new DateOnly(2027, 1, 10),
            TaskPriority.High,
            true), model.ToInput());
    }

    [Fact]
    public void Validate_WhenPhaseSelectedWithoutProject_ReportsPhaseError()
    {
        var model = TaskFormModel.ForCreate(projectId: null, phaseId: 9);

        var error = Assert.Single(model.Validate(new ValidationContext(model)));

        Assert.Contains("A phase can only be selected when a project is selected.", error.ErrorMessage);
        Assert.Contains(nameof(TaskFormModel.PhaseId), error.MemberNames);
    }

    [Theory]
    [InlineData(4, null)]
    [InlineData(4, 9)]
    [InlineData(null, null)]
    public void Validate_WithValidPlacement_ReturnsNoErrors(int? projectId, int? phaseId)
    {
        var model = TaskFormModel.ForCreate(projectId, phaseId);

        Assert.Empty(model.Validate(new ValidationContext(model)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void DataAnnotations_RejectBlankOrWhitespaceTitle(string title)
    {
        var model = TaskFormModel.ForCreate(projectId: null, phaseId: null);
        model.Title = title;
        var results = new List<ValidationResult>();

        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);

        Assert.Contains(results, result => result.ErrorMessage == "Task title is required.");
    }
}
