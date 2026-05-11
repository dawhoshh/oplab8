using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Клас-менеджер футбольного клубу, що керує всіма даними.
/// Відношення: РЕАЛІЗАЦІЯ (Realization) інтерфейсу ISearchable.
/// Відношення: АГРЕГАЦІЯ (Aggregation) списків гравців, ігор та стадіонів.
/// </summary>
public class FootballClubManager : ISearchable
{
    private readonly List<Player> _players;
    private readonly List<Game> _games;
    private readonly List<Stadium> _stadiums;

    /// <summary>
    /// Конструктор менеджера, що ініціалізує порожні списки.
    /// </summary>
    public FootballClubManager()
    {
        _players = new List<Player>();
        _games = new List<Game>();
        _stadiums = new List<Stadium>();
    }

    // ================= КЕРУВАННЯ ГРАВЦЯМИ =================

    /// <summary>
    /// Додає гравця до системи.
    /// </summary>
    public void AddPlayer(Player player) => _players.Add(player);

    /// <summary>
    /// Видаляє гравця із системи.
    /// </summary>
    public void RemovePlayer(Player player) => _players.Remove(player);

    /// <summary>
    /// Отримує список усіх гравців.
    /// </summary>
    public IEnumerable<Player> GetAllPlayers() => _players.AsReadOnly();

    // ================= КЕРУВАННЯ ІГРАМИ =================

    /// <summary>
    /// Додає гру до розкладу.
    /// </summary>
    public void AddGame(Game game) => _games.Add(game);

    /// <summary>
    /// Видаляє гру з розкладу.
    /// </summary>
    public void RemoveGame(Game game) => _games.Remove(game);

    /// <summary>
    /// Сортування ігор за датою проведення.
    /// </summary>
    public IEnumerable<Game> GetGamesSortedByDate() => _games.OrderBy(g => g.Date);

    // ================= КЕРУВАННЯ СТАДІОНАМИ =================

    /// <summary>
    /// Додає стадіон до списку доступних.
    /// </summary>
    public void AddStadium(Stadium stadium) => _stadiums.Add(stadium);
    
    /// <summary>
    /// Видаляє стадіон зі списку.
    /// </summary>
    public void RemoveStadium(Stadium stadium) => _stadiums.Remove(stadium);

    // ================= РЕАЛІЗАЦІЯ ISearchable =================

    /// <summary>
    /// Реалізація пошуку гравця за ім'ям або прізвищем.
    /// </summary>
    public IEnumerable<Player> SearchPlayersByName(string name)
    {
        return _players.Where(p => p.FirstName.Contains(name, StringComparison.OrdinalIgnoreCase) || 
                                   p.LastName.Contains(name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Реалізація пошуку гри.
    /// </summary>
    public IEnumerable<Game> SearchGames(DateTime date, string opponentName)
    {
        return _games.Where(g => g.Date.Date == date.Date && 
                                 g.OpponentName.Equals(opponentName, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Реалізація пошуку стадіону.
    /// </summary>
    public Stadium SearchStadiumByName(string name)
    {
        return _stadiums.FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }
}