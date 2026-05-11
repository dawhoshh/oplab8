/// <summary>
/// Перерахування для статусу гравця.
/// </summary>
public enum PlayerStatus
{
    Active,
    Reserve,
    Disqualified
}

/// <summary>
/// Перерахування для стану здоров'я гравця.
/// </summary>
public enum HealthStatus
{
    Healthy,
    Injured,
    Rehabilitation
}

/// <summary>
/// Перерахування для результату гри.
/// </summary>
public enum MatchResult
{
    Won,
    Lost,
    Draw,
    NotPlayed
}