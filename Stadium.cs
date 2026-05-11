/// <summary>
/// Клас, що представляє футбольний стадіон.
/// </summary>
public class Stadium
{
    /// <summary>
    /// Назва стадіону.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Місткість стадіону.
    /// </summary>
    public int Capacity { get; set; }

    /// <summary>
    /// Ціна за одне місце.
    /// </summary>
    public decimal TicketPrice { get; set; }

    /// <summary>
    /// Конструктор класу Stadium.
    /// </summary>
    public Stadium(string name, int capacity, decimal ticketPrice)
    {
        Name = name;
        Capacity = capacity;
        TicketPrice = ticketPrice;
    }
    
    /// <summary>
    /// Метод, що демонструє відношення ЗАЛЕЖНОСТІ (Dependency).
    /// Стадіон використовує об'єкт Game для перевірки, але не зберігає його як поле.
    /// </summary>
    /// <param name="game">Гра для перевірки.</param>
    /// <returns>True, якщо стадіон може вмістити всіх глядачів гри.</returns>
    public bool CanHostGame(Game game)
    {
        return Capacity >= game.AttendeesCount;
    }
}