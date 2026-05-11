using System;

/// <summary>
/// Клас гравця, що успадковує клас Person. 
/// Відношення: УЗАГАЛЬНЕННЯ (Generalization).
/// </summary>
public class Player : Person
{
    /// <summary>
    /// Статус гравця у команді.
    /// </summary>
    public PlayerStatus Status { get; set; }

    /// <summary>
    /// Стан здоров'я гравця.
    /// </summary>
    public HealthStatus Health { get; set; }

    private decimal _salary;

    /// <summary>
    /// Зарплатня гравця (з інкапсульованою перевіркою).
    /// </summary>
    public decimal Salary
    {
        get => _salary;
        set
        {
            if (value < 0)
                throw new FootballException("Зарплатня не може бути від'ємною.");
            _salary = value;
        }
    }

    /// <summary>
    /// Конструктор класу Player.
    /// </summary>
    public Player(string firstName, string lastName, DateTime dateOfBirth, decimal salary) 
        : base(firstName, lastName, dateOfBirth)
    {
        Salary = salary;
        Status = PlayerStatus.Active;
        Health = HealthStatus.Healthy;
    }
}