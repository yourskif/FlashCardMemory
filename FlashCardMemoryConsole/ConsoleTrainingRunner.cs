using System;
using System.Linq;
using Domain.Entities;
using Domain.Services;
using FlashCardMemory.Persistence.Data;

namespace FlashCardMemoryConsole
{
    internal class ConsoleTrainingRunner
    {
        private readonly FlashcardsDbContext _db;

        public ConsoleTrainingRunner(FlashcardsDbContext db)
        {
            _db = db;
        }

        public void Run()
        {
            // Завантажуємо всі картки з БД в пам'ять
            var cards = _db.Cards.ToList();

            if (!cards.Any())
            {
                Console.WriteLine("Немає карток для тренування.");
                return;
            }

            var training = new TrainingService(cards);

            Console.WriteLine("\n=== Починаємо тренування ===\n");

            var now = DateTime.UtcNow;

            // Простий цикл на кілька кроків
            for (int i = 0; i < 3; i++)
            {
                var next = training.GetNextCard(now);

                if (next is null)
                {
                    Console.WriteLine("Немає карток для показу. Усе закінчено.");
                    break;
                }

                Console.WriteLine($"Слово: {next.Word}");
                Console.WriteLine("Введи переклад (для демо можна просто натиснути Enter):");
                var userAnswer = Console.ReadLine();

                // Для демо: вважаємо, що відповідь завжди правильна
                bool isCorrect = true;

                training.ProcessAnswer(next, isCorrect, now);
                Console.WriteLine($"Відповідь {(isCorrect ? "правильна" : "неправильна")}, box = {next.Box}");
                Console.WriteLine();

                // Оновлюємо картку в БД
                _db.Cards.Update(next);
                _db.SaveChanges();
            }

            Console.WriteLine("Тренування завершено (демо-варіант).");
        }
    }
}
