using System;
using System.Collections.Generic;

/// <summary>
/// Клас, що описує футбольну гру.
/// </summary>
public class Game
{
    /// <summary>
    /// Назва команди-супротивника.
    /// </summary>
    public string OpponentName { get; set; }

    /// <summary>
    /// Дата проведення гри.
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Кількість присутніх глядачів.
    /// </summary>
    public int AttendeesCount { get; set; }

    /// <summary>
    /// Результат гри.
    /// </summary>
    public MatchResult Result { get; set; }

    /// <summary>
    /// Відношення: АСОЦІАЦІЯ (Association). 
    /// Гра має посилання на стадіон, де вона проходить. Вони існують незалежно один від одного.
    /// </summary>
    public Stadium Location { get; set; }

    /// <summary>
    /// Відношення: АГРЕГАЦІЯ (Aggregation). 
    /// Гра містить список гравців, але гравці існують незалежно від конкретної гри.
    /// </summary>
    public List<Player> ParticipatingPlayers { get; private set; }

    /// <summary>
    /// Відношення: КОМПОЗИЦІЯ (Composition).
    /// Об'єкт рахунку створюється всередині гри і не має сенсу/не існує поза її межами.
    /// </summary>
    private MatchScore _score;

    /// <summary>
    /// Конструктор гри.
    /// </summary>
    public Game(string opponentName, DateTime date)
    {
        OpponentName = string.IsNullOrWhiteSpace(opponentName) ? throw new FootballException("Ім'я супротивника не може бути порожнім.") : opponentName;
        Date = date;
        Result = MatchResult.NotPlayed;
        ParticipatingPlayers = new List<Player>();
        
        // Жорстке створення об'єкту всередині конструктора (Композиція)
        _score = new MatchScore();
    }

    /// <summary>
    /// Додавання гравця на гру.
    /// </summary>
    /// <param name="player">Об'єкт гравця.</param>
    public void AddPlayer(Player player)
    {
        if (player == null) throw new ArgumentNullException(nameof(player));
        if (!ParticipatingPlayers.Contains(player))
        {
            ParticipatingPlayers.Add(player);
        }
    }

    /// <summary>
    /// Видалення гравця з гри.
    /// </summary>
    /// <param name="player">Об'єкт гравця.</param>
    public void RemovePlayer(Player player)
    {
        if (player != null && ParticipatingPlayers.Contains(player))
        {
            ParticipatingPlayers.Remove(player);
        }
    }

    /// <summary>
    /// Встановлення результату та рахунку гри.
    /// </summary>
    public void SetMatchResult(MatchResult result, int scored, int conceded)
    {
        Result = result;
        _score.GoalsScored = scored;
        _score.GoalsConceded = conceded;
    }
}