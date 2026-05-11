using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        // Налаштування для відображення українських символів
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        FootballClubManager manager = new FootballClubManager();
        
        // 1. УПРАВЛІННЯ ГРАВЦЕМ
        Console.WriteLine("--- 1. Управління гравцем ---");
        
        // 1.1 Додати гравця
        Player p1 = new Player("Іван", "Петров", new DateTime(2000, 1, 1), 50000m);
        Player p2 = new Player("Олексій", "Сидоров", new DateTime(1995, 5, 10), 60000m);
        manager.AddPlayer(p1);
        manager.AddPlayer(p2);
        Console.WriteLine("1.1. Додано гравців: Петров, Сидоров.");

        // 1.3 Зміна даних про гравця (всі підпункти 1.3.1 - 1.3.6)
        p1.FirstName = "Іоан";
        p1.LastName = "Петренко";
        p1.DateOfBirth = new DateTime(2000, 2, 2);
        p1.Status = PlayerStatus.Reserve;
        p1.Health = HealthStatus.Injured;
        p1.Salary = 55000m;
        Console.WriteLine("1.3. Дані гравця успішно змінено (ім'я, прізвище, дата, статуси, зарплатня).");

        // 1.4 Перегляд інформації про гравця
        Console.WriteLine($"1.4. Інфо про гравця: {p1.FirstName} {p1.LastName}, Дата нар.: {p1.DateOfBirth.ToShortDateString()}, Статус: {p1.Status}, Здоров'я: {p1.Health}, ЗП: {p1.Salary}");

        // 1.5 Перегляд всього списку гравців
        Console.WriteLine("1.5. Весь список гравців:");
        foreach (var p in manager.GetAllPlayers())
        {
            Console.WriteLine($"   - {p.FirstName} {p.LastName}");
        }

        // 1.2 Видалити гравця
        manager.RemovePlayer(p2);
        Console.WriteLine("1.2. Гравця Сидоров видалено.\n");

        
        // 2. УПРАВЛІННЯ ІГРАМИ
        Console.WriteLine("--- 2. Управління іграми ---");
        
        // 2.1 Додати гру
        Game g1 = new Game("Динамо", new DateTime(2026, 6, 1));
        Game g2 = new Game("Шахтар", new DateTime(2026, 6, 15));
        Game g3 = new Game("Арсенал", new DateTime(2026, 5, 20)); 
        manager.AddGame(g1);
        manager.AddGame(g2);
        manager.AddGame(g3);
        Console.WriteLine("2.1. Додано ігри проти: Динамо, Шахтар, Арсенал.");

        // 2.3 Зміна даних про гру
        g1.AddPlayer(p1); // 2.3.1 Додати гравця
        g1.RemovePlayer(p1); // 2.3.2 Видалити гравця (демо)
        g1.AddPlayer(p1); // Повертаємо назад
        g1.Date = new DateTime(2026, 6, 2); // 2.3.3 Змінити дату
        g1.AttendeesCount = 15000; // 2.3.5 Зміна кількості глядачів
        g1.SetMatchResult(MatchResult.Won, 2, 0); // 2.3.6 Введення результату
        g3.SetMatchResult(MatchResult.Lost, 1, 3);
        Console.WriteLine("2.3. Дані гри з Динамо змінено (додано/видалено гравців, змінено дату, глядачів, введено рахунок).");

        // 2.4 Перегляд інформації про гру
        Console.WriteLine($"2.4. Інфо про гру: Проти '{g1.OpponentName}', Дата: {g1.Date.ToShortDateString()}, Глядачів: {g1.AttendeesCount}, Результат: {g1.Result}, Заявлено гравців: {g1.ParticipatingPlayers.Count}");

        // 2.5 Перегляд всього списку ігор
        Console.WriteLine("2.5.1. Список ігор (сортування за датою):");
        foreach (var g in manager.GetGamesSortedByDate())
        {
            Console.WriteLine($"   - {g.Date.ToShortDateString()} проти {g.OpponentName}");
        }

        Console.WriteLine("2.5.2. Список ігор за результатами (Виграні, Програні, Нічия, Ще не проведені):");
        foreach (MatchResult res in Enum.GetValues(typeof(MatchResult)))
        {
            var gamesCount = manager.GetGamesSortedByDate().Count(g => g.Result == res);
            Console.WriteLine($"   [{res}]: {gamesCount} ігор");
        }

        // 2.2 Видалити гру
        manager.RemoveGame(g2);
        Console.WriteLine("2.2. Гру проти Шахтар видалено.\n");

        
        // 3. УПРАВЛІННЯ ФУТБОЛЬНИМИ СТАДІОНАМИ
        Console.WriteLine("--- 3. Управління футбольними стадіонами ---");
        
        // 3.1 Додати стадіон
        Stadium s1 = new Stadium("Арена Львів", 30000, 200m);
        Stadium s2 = new Stadium("Старий Стадіон", 5000, 50m);
        manager.AddStadium(s1);
        manager.AddStadium(s2);
        Console.WriteLine("3.1. Додано стадіони: Арена Львів, Старий Стадіон.");

        // 3.3 Зміна даних стадіону
        s1.Capacity = 34915;   // 3.3.1 Зміна кількості місць
        s1.TicketPrice = 250m; // 3.3.2 Зміна ціни за місце
        Console.WriteLine("3.3. Змінено місткість та ціну квитків для Арена Львів.");

        // Прив'язуємо стадіон до ігор (виконання пункту 2.3.4 - зміна місця проведення гри)
        g1.Location = s1; 
        g3.Location = s1;

        // 3.4 Перегляд інформації про стадіон
        Console.WriteLine($"3.4. Інформація про стадіон '{s1.Name}':");
        Console.WriteLine($"   3.4.1. Кількість місць: {s1.Capacity}");
        Console.WriteLine($"   3.4.2. Ціна за місце: {s1.TicketPrice} грн");
        Console.WriteLine($"   3.4.3. Дата проведення ігор та команди, які будуть грати:");
        
        var stadiumGames = manager.GetGamesSortedByDate().Where(g => g.Location == s1);
        foreach (var sg in stadiumGames)
        {
            Console.WriteLine($"          * {sg.Date.ToShortDateString()} | Матч: проти {sg.OpponentName}");
        }

        // 3.2 Видалити стадіон
        manager.RemoveStadium(s2);
        Console.WriteLine("3.2. Стадіон 'Старий Стадіон' видалено.\n");

        
        // 4. ПОШУК
        Console.WriteLine("--- 4. Пошук ---");
        
        // 4.1 Пошук гравця
        Console.WriteLine("4.1. Пошук гравця за прізвищем 'Петренко':");
        foreach (var p in manager.SearchPlayersByName("Петренко"))
            Console.WriteLine($"   -> Знайдено: {p.FirstName} {p.LastName}");

        // 4.2 Пошук гри
        Console.WriteLine("4.2. Пошук гри за датою (02.06.2026) та назвою 'Динамо':");
        foreach (var g in manager.SearchGames(new DateTime(2026, 6, 2), "Динамо"))
            Console.WriteLine($"   -> Знайдено гру проти {g.OpponentName}");

        // 4.3 Пошук стадіону
        Console.WriteLine("4.3. Пошук стадіону за назвою 'Арена Львів':");
        var foundStadium = manager.SearchStadiumByName("Арена Львів");
        if (foundStadium != null)
            Console.WriteLine($"   -> Знайдено стадіон: {foundStadium.Name} (Місткість: {foundStadium.Capacity})");
        
        Console.WriteLine("\nРоботу програми успішно завершено.");
    }
}