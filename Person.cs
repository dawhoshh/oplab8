using System;

/// <summary>
/// Абстрактний базовий клас, що представляє людину.
/// Демонструє принцип Абстракції.
/// </summary>
public abstract class Person
{
    /// <summary>
    /// Ім'я.
    /// </summary>
    public string FirstName { get; set; }

    /// <summary>
    /// Прізвище.
    /// </summary>
    public string LastName { get; set; }

    /// <summary>
    /// Дата народження.
    /// </summary>
    public DateTime DateOfBirth { get; set; }

    /// <summary>
    /// Захищений конструктор базового класу.
    /// </summary>
    protected Person(string firstName, string lastName, DateTime dateOfBirth)
    {
        FirstName = string.IsNullOrWhiteSpace(firstName) ? throw new ArgumentException("Ім'я не може бути порожнім.") : firstName;
        LastName = string.IsNullOrWhiteSpace(lastName) ? throw new ArgumentException("Прізвище не може бути порожнім.") : lastName;
        DateOfBirth = dateOfBirth;
    }
}