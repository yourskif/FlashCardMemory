using System;
using FlashCardMemory.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace FlashCardMemoryConsole
{
    internal static class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            // Створюємо опції для контексту (OnConfiguring підтягне SQLite)
            var options = new DbContextOptionsBuilder<FlashcardsDbContext>()
                .Options;

            using var db = new FlashcardsDbContext(options);

            // 1. Ініціалізуємо БД (EnsureDeleted + EnsureCreated + seed)
            DbInitializer.RecreateAndSeed(db);

            // 2. Запускаємо тренування
            var runner = new ConsoleTrainingRunner(db);
            runner.Run();

            Console.WriteLine("Натисніть Enter для завершення.");
            Console.ReadLine();
        }
    }
}
