using DevProjectTracker.Domain;

namespace DevProjectTracker.Tests.Domain;

public sealed class ProjectDashboardTests
{
    private static readonly DateOnly Today = new(2027, 1, 15);

    [Fact]
    public void OrderCards_UsesStatusDateNameAndIdInOrder()
    {
        Project[] projects =
        [
            CreateProject(1, "Paused project", ProjectStatus.Paused, Today.AddDays(-30)),
            CreateProject(2, "Done project", ProjectStatus.Done, Today.AddDays(-30)),
            CreateProject(3, "Ongoing no end", ProjectStatus.Ongoing),
            CreateProject(4, "Ongoing later", ProjectStatus.Ongoing, Today.AddDays(10)),
            CreateProject(5, "Ongoing today", ProjectStatus.Ongoing, Today),
            CreateProject(6, "Not started no end", ProjectStatus.NotStarted),
            CreateProject(7, "Not started future", ProjectStatus.NotStarted, Today.AddDays(5)),
            CreateProject(8, "Behind later", ProjectStatus.Ongoing, Today.AddDays(-1)),
            CreateProject(9, "beta behind", ProjectStatus.NotStarted, Today.AddDays(-2)),
            CreateProject(10, "Alpha behind", ProjectStatus.Ongoing, Today.AddDays(-2)),
            CreateProject(11, "ongoing TODAY", ProjectStatus.Ongoing, Today)
        ];

        var ordered = ProjectDashboard.OrderCards(projects.Reverse(), Today);

        Assert.Equal(
            new[] { 10, 9, 8, 5, 11, 4, 3, 7, 6, 1, 2 },
            ordered.Select(project => project.Id));
    }

    [Fact]
    public void CountByEffectiveStatus_CountsEachProjectOnceAndIncludesZeroCounts()
    {
        Project[] projects =
        [
            CreateProject(1, "Past due not started", ProjectStatus.NotStarted, Today.AddDays(-1)),
            CreateProject(2, "Past due ongoing", ProjectStatus.Ongoing, Today.AddDays(-1)),
            CreateProject(3, "Future ongoing", ProjectStatus.Ongoing, Today.AddDays(1)),
            CreateProject(4, "No end date not started", ProjectStatus.NotStarted),
            CreateProject(5, "Past due paused", ProjectStatus.Paused, Today.AddDays(-1)),
            CreateProject(6, "Past due done", ProjectStatus.Done, Today.AddDays(-1)),
            CreateProject(7, "No end date done", ProjectStatus.Done)
        ];

        var counts = ProjectDashboard.CountByEffectiveStatus(projects, Today);

        Assert.Equal(5, counts.Count);
        Assert.Equal(2, counts[EffectiveProjectStatus.Behind]);
        Assert.Equal(1, counts[EffectiveProjectStatus.Ongoing]);
        Assert.Equal(1, counts[EffectiveProjectStatus.NotStarted]);
        Assert.Equal(1, counts[EffectiveProjectStatus.Paused]);
        Assert.Equal(2, counts[EffectiveProjectStatus.Done]);
    }

    [Fact]
    public void CountByEffectiveStatus_WithNoProjects_ReturnsAllFiveStatusesAtZero()
    {
        var counts = ProjectDashboard.CountByEffectiveStatus([], Today);

        Assert.Equal(5, counts.Count);
        foreach (var status in Enum.GetValues<EffectiveProjectStatus>())
        {
            Assert.True(counts.ContainsKey(status));
            Assert.Equal(0, counts[status]);
        }
    }

    private static Project CreateProject(int id, string name, ProjectStatus status, DateOnly? endDate = null)
    {
        return new Project
        {
            Id = id,
            Name = name,
            Status = status,
            ProposedEndDate = endDate
        };
    }
}
