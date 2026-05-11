/// <summary>
/// Допоміжний клас рахунку гри.
/// Використовується для демонстрації відношення Композиції.
/// </summary>
public class MatchScore
{
    /// <summary>
    /// Забиті голи.
    /// </summary>
    public int GoalsScored { get; set; }

    /// <summary>
    /// Пропущені голи.
    /// </summary>
    public int GoalsConceded { get; set; }
}