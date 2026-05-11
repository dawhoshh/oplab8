using System;
using System.Collections.Generic;

/// <summary>
/// Інтерфейс для пошуку в системі управління футболом. 
/// Використовується для демонстрації відношення РЕАЛІЗАЦІЇ (Realization).
/// </summary>
public interface ISearchable
{
    /// <summary>
    /// Пошук гравців за ім'ям або прізвищем.
    /// </summary>
    IEnumerable<Player> SearchPlayersByName(string name);

    /// <summary>
    /// Пошук гри за датою та супротивником.
    /// </summary>
    IEnumerable<Game> SearchGames(DateTime date, string opponentName);

    /// <summary>
    /// Пошук стадіону за назвою.
    /// </summary>
    Stadium SearchStadiumByName(string name);
}