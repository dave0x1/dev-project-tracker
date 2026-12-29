namespace DevProjectTracker.Domain;

/// <summary>
/// The stored manual project status. Behind is never stored; see <see cref="EffectiveProjectStatus"/>.
/// Values are persisted as integers and must not be reordered.
/// </summary>
public enum ProjectStatus
{
    NotStarted = 0,
    Ongoing = 1,
    Paused = 2,
    Done = 3
}

/// <summary>
/// The computed display status. Values follow the dashboard display order.
/// </summary>
public enum EffectiveProjectStatus
{
    Behind = 0,
    Ongoing = 1,
    NotStarted = 2,
    Paused = 3,
    Done = 4
}

/// <summary>
/// The stored task priority. Values are persisted as integers and must not be reordered.
/// </summary>
public enum TaskPriority
{
    None = 0,
    Low = 1,
    Medium = 2,
    High = 3
}
