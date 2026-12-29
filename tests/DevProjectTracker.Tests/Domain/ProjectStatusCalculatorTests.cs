using DevProjectTracker.Domain;

namespace DevProjectTracker.Tests.Domain;

public sealed class ProjectStatusCalculatorTests
{
    private static readonly DateOnly Today = new(2027, 1, 15);

    [Theory]
    [InlineData(ProjectStatus.Done, null, EffectiveProjectStatus.Done)]
    [InlineData(ProjectStatus.Done, -1, EffectiveProjectStatus.Done)]
    [InlineData(ProjectStatus.Done, 0, EffectiveProjectStatus.Done)]
    [InlineData(ProjectStatus.Done, 1, EffectiveProjectStatus.Done)]
    [InlineData(ProjectStatus.Paused, null, EffectiveProjectStatus.Paused)]
    [InlineData(ProjectStatus.Paused, -1, EffectiveProjectStatus.Paused)]
    [InlineData(ProjectStatus.Paused, 0, EffectiveProjectStatus.Paused)]
    [InlineData(ProjectStatus.Paused, 1, EffectiveProjectStatus.Paused)]
    [InlineData(ProjectStatus.NotStarted, null, EffectiveProjectStatus.NotStarted)]
    [InlineData(ProjectStatus.NotStarted, -1, EffectiveProjectStatus.Behind)]
    [InlineData(ProjectStatus.NotStarted, 0, EffectiveProjectStatus.NotStarted)]
    [InlineData(ProjectStatus.NotStarted, 1, EffectiveProjectStatus.NotStarted)]
    [InlineData(ProjectStatus.Ongoing, null, EffectiveProjectStatus.Ongoing)]
    [InlineData(ProjectStatus.Ongoing, -1, EffectiveProjectStatus.Behind)]
    [InlineData(ProjectStatus.Ongoing, 0, EffectiveProjectStatus.Ongoing)]
    [InlineData(ProjectStatus.Ongoing, 1, EffectiveProjectStatus.Ongoing)]
    public void GetEffectiveStatus_FollowsTruthTable(
        ProjectStatus manualStatus,
        int? proposedEndDateOffsetDays,
        EffectiveProjectStatus expected)
    {
        DateOnly? proposedEndDate = proposedEndDateOffsetDays is { } offset
            ? Today.AddDays(offset)
            : null;

        var effectiveStatus = ProjectStatusCalculator.GetEffectiveStatus(
            manualStatus,
            proposedEndDate,
            Today);

        Assert.Equal(expected, effectiveStatus);
    }

    [Theory]
    [InlineData(ProjectStatus.NotStarted)]
    [InlineData(ProjectStatus.Ongoing)]
    public void GetEffectiveStatus_IsBehindOnlyTheDayAfterTheProposedEndDate(ProjectStatus manualStatus)
    {
        var proposedEndDate = Today;

        Assert.Equal(
            manualStatus == ProjectStatus.Ongoing
                ? EffectiveProjectStatus.Ongoing
                : EffectiveProjectStatus.NotStarted,
            ProjectStatusCalculator.GetEffectiveStatus(manualStatus, proposedEndDate, proposedEndDate.AddDays(-1)));
        Assert.Equal(
            manualStatus == ProjectStatus.Ongoing
                ? EffectiveProjectStatus.Ongoing
                : EffectiveProjectStatus.NotStarted,
            ProjectStatusCalculator.GetEffectiveStatus(manualStatus, proposedEndDate, proposedEndDate));
        Assert.Equal(
            EffectiveProjectStatus.Behind,
            ProjectStatusCalculator.GetEffectiveStatus(manualStatus, proposedEndDate, proposedEndDate.AddDays(1)));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    [InlineData(99)]
    public void GetEffectiveStatus_WithUndefinedManualStatus_Throws(int statusValue)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ProjectStatusCalculator.GetEffectiveStatus(
            (ProjectStatus)statusValue,
            Today,
            Today));
    }

    [Fact]
    public void GetEffectiveStatus_ForProject_UsesProjectFields()
    {
        var project = new Project
        {
            Status = ProjectStatus.Ongoing,
            ProposedEndDate = Today.AddDays(-1)
        };

        var effectiveStatus = ProjectStatusCalculator.GetEffectiveStatus(project, Today);

        Assert.Equal(EffectiveProjectStatus.Behind, effectiveStatus);
    }
}
