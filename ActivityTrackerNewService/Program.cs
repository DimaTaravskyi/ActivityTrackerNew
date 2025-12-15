using System;
using ActivityTrackerApp;

namespace ActivityTrackerConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Створення трекера з денною ціллю
            ActivityTracker tracker = new ActivityTracker(10000);

            // Додавання кроків
            tracker.AddSteps(2500);
            tracker.AddSteps(1800);

            // Вивід поточного стану
            PrintTrackerInfo(tracker);

            // Скидання дня
            tracker.ResetDay();

            Console.WriteLine("\nПісля скидання дня:");
            PrintTrackerInfo(tracker);
        }

        static void PrintTrackerInfo(ActivityTracker tracker)
        {
            Console.WriteLine($"Кількість кроків: {tracker.Steps}");
            Console.WriteLine($"Денна ціль: {tracker.DailyGoal}");
            Console.WriteLine($"Прогрес: {tracker.GetProgress()}%");
        }
    }
}