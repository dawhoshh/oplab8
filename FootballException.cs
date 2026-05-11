using System;
/// <summary>
/// Кастомний клас виключення для предметної галузі "Футбол".
/// Демонструє обробку виключних ситуацій.
/// </summary>
public class FootballException : Exception
{
    /// <summary>
    /// Ініціалізує новий екземпляр класу FootballException з вказаним повідомленням про помилку.
    /// </summary>
    /// <param name="message">Повідомлення, що описує помилку.</param>
    public FootballException(string message) : base(message) { }
}