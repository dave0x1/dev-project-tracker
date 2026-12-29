using DevProjectTracker.Domain;

namespace DevProjectTracker.Tests.Domain;

public sealed class ProjectProgressTests
{
    [Fact]
    public void FromTasks_WithNoTasks_ReportsNoTasksAndZeroValues()
    {
        var progress = ProjectProgress.FromTasks([]);

        Assert.False(progress.HasTasks);
        Assert.Equal(0, progress.CompletedCount);
        Assert.Equal(0, progress.TotalCount);
        Assert.Equal(0d, progress.Fraction);
        Assert.Equal(0, progress.Percent);
    }

    [Fact]
    public void FromTasks_CountsCompletedAndTotalTasks()
    {
        TaskItem[] tasks =
        [
            new() { Title = "One", IsDone = true },
            new() { Title = "Two", IsDone = false },
            new() { Title = "Three", IsDone = true },
            new() { Title = "Four", IsDone = false }
        ];

        var progress = ProjectProgress.FromTasks(tasks);

        Assert.True(progress.HasTasks);
        Assert.Equal(2, progress.CompletedCount);
        Assert.Equal(4, progress.TotalCount);
        Assert.Equal(0.5d, progress.Fraction);
        Assert.Equal(50, progress.Percent);
    }

    [Theory]
    [InlineData(0, 4, 0, 0d)]
    [InlineData(1, 4, 25, 0.25d)]
    [InlineData(1, 3, 33, 1d / 3d)]
    [InlineData(2, 3, 67, 2d / 3d)]
    [InlineData(4, 4, 100, 1d)]
    [InlineData(199, 200, 100, 0.995d)]
    public void FromCounts_ProducesExpectedPercentAndFraction(
        int completed,
        int total,
        int expectedPercent,
        double expectedFraction)
    {
        var progress = new ProjectProgress(completed, total);

        Assert.Equal(expectedPercent, progress.Percent);
        Assert.Equal(expectedFraction, progress.Fraction, precision: 10);
    }

    [Fact]
    public void PercentAndFraction_StayWithinBoundsForEveryValidCount()
    {
        for (var total = 0; total <= 25; total++)
        {
            for (var completed = 0; completed <= total; completed++)
            {
                var progress = new ProjectProgress(completed, total);

                Assert.InRange(progress.Percent, 0, 100);
                Assert.InRange(progress.Fraction, 0d, 1d);
                Assert.Equal(total > 0, progress.HasTasks);
            }
        }
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -1)]
    [InlineData(-1, -1)]
    [InlineData(2, 1)]
    public void Constructor_WithInvalidCounts_Throws(int completed, int total)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ProjectProgress(completed, total));
    }

    [Fact]
    public void FromTasks_WithNull_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => ProjectProgress.FromTasks(null!));
    }
}
