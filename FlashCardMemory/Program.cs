using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FlashCardMemory
{
    internal static class Program
    {
        // Усі користувачі (в пам'яті)
        private static readonly List<User> Users = new();

        // Усі картки всіх користувачів
        private static readonly List<Card> Cards = new();

        // Поточний користувач
        private static User _currentUser = null!;

        // Двигун навчання для поточного користувача
        private static TrainingService _trainingService = null!;

        // Налаштування інтервалів
        private static bool DebugMode;
        private static double IntervalFactor = 1.0;

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            LoginOrRegister();
            SeedInitialCards();
            RecreateTrainingService();

            RunMainMenu();
        }

        // -------- ЛОГІН / РЕЄСТРАЦІЯ --------

        private static void LoginOrRegister()
        {
            Console.WriteLine("=== Логін / Реєстрація ===");
            Console.Write("Введіть ім'я користувача: ");
            string name = Console.ReadLine() ?? string.Empty;

            User? user = Users.FirstOrDefault(u =>
                u.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                int nextId = Users.Count == 0 ? 1 : Users.Max(u => u.Id) + 1;

                user = new User
                {
                    Id = nextId,
                    Name = name
                };

                Users.Add(user);
                Console.WriteLine("Створено нового користувача: " + name);
            }
            else
            {
                Console.WriteLine("Ласкаво просимо, " + name + "!");
            }

            _currentUser = user;
            Console.WriteLine();
        }

        private static IEnumerable<Card> GetUserCards()
        {
            return Cards.Where(c => c.UserId == _currentUser.Id);
        }

        private static void RecreateTrainingService()
        {
            List<Card> userCards = GetUserCards().ToList();
            _trainingService = new TrainingService(userCards, intervalFactor: IntervalFactor);
        }

        // -------- ГОЛОВНЕ МЕНЮ --------

        private static void RunMainMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== Головне меню (користувач: " + _currentUser.Name + ") ===");
                Console.WriteLine("1) Адміністративний режим (CRUD)");
                Console.WriteLine("2) Режим навчання");
                Console.WriteLine("0) Вихід");
                Console.Write("Ваш вибір: ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        RunAdminMenu();
                        break;
                    case "2":
                        RunTrainingMode();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір, спробуйте ще раз.");
                        break;
                }
            }
        }

        // -------- МЕНЮ АДМІНІСТРАТОРА --------

        private static void RunAdminMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== Меню адміністратора ===");
                Console.WriteLine("1) Додати картку (англ → укр)");
                Console.WriteLine("2) Переглянути всі картки");
                Console.WriteLine("3) Редагувати картку");
                Console.WriteLine("4) Видалити картку");
                Console.WriteLine("5) Налаштування");
                Console.WriteLine("0) Повернутися в головне меню");
                Console.Write("Ваш вибір: ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        AddCard();
                        RecreateTrainingService();
                        break;
                    case "2":
                        ShowAllCards();
                        break;
                    case "3":
                        EditCard();
                        RecreateTrainingService();
                        break;
                    case "4":
                        DeleteCard();
                        RecreateTrainingService();
                        break;
                    case "5":
                        RunSettingsMenu();
                        RecreateTrainingService();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір, спробуйте ще раз.");
                        break;
                }
            }
        }

        private static void RunSettingsMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== Налаштування ===");
                Console.WriteLine("Debug Mode: " + (DebugMode ? "Увімкнено" : "Вимкнено"));
                Console.WriteLine("Interval factor: " + IntervalFactor);
                Console.WriteLine("1) Перемкнути Debug Mode (1.0 ↔ 0.01)");
                Console.WriteLine("0) Назад");
                Console.Write("Ваш вибір: ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        DebugMode = !DebugMode;
                        IntervalFactor = DebugMode ? 0.01 : 1.0;
                        Console.WriteLine("Debug Mode тепер: " + (DebugMode ? "Увімкнено" : "Вимкнено"));
                        Console.WriteLine("Interval factor: " + IntervalFactor);
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Невірний вибір.");
                        break;
                }
            }
        }

        private static void AddCard()
        {
            Console.Write("Введіть англійське слово: ");
            string word = Console.ReadLine() ?? string.Empty;

            Console.Write("Введіть український переклад: ");
            string def = Console.ReadLine() ?? string.Empty;

            int nextId = Cards.Count == 0 ? 1 : Cards.Max(c => c.Id) + 1;

            Card card = new()
            {
                Id = nextId,
                Word = word,
                Definition = def,
                Box = 0,
                NextShowTime = DateTime.Now,
                ErrorCount = 0,
                IsHard = false,
                UserId = _currentUser.Id
            };

            Cards.Add(card);

            Console.WriteLine("Картку додано.");
        }

        private static void ShowAllCards()
        {
            List<Card> userCards = GetUserCards().ToList();
            if (userCards.Count == 0)
            {
                Console.WriteLine("Немає карток.");
                return;
            }

            const int wordWidth = 15;
            const int defWidth = 20;

            Console.WriteLine(new string('-', 80));
            Console.WriteLine(
                string.Format(
                    "{0,2} | {1} | {2} | {3,3} | {4,-19} | {5,3} | {6}",
                    "Id",
                    "EN Word".PadRight(wordWidth),
                    "UA Definition".PadRight(defWidth),
                    "Box",
                    "NextShowTime",
                    "Err",
                    "Hard"));
            Console.WriteLine(new string('-', 80));

            foreach (Card c in userCards)
            {
                string word = c.Word ?? string.Empty;
                string def = string.IsNullOrWhiteSpace(c.Definition) ? "(порожньо)" : c.Definition;

                if (word.Length > wordWidth)
                {
                    word = word[..wordWidth];
                }

                if (def.Length > defWidth)
                {
                    def = def[..defWidth];
                }

                Console.WriteLine(
                    string.Format(
                        "{0,2} | {1} | {2} | {3,3} | {4:yyyy-MM-dd HH:mm:ss} | {5,3} | {6}",
                        c.Id,
                        word.PadRight(wordWidth),
                        def.PadRight(defWidth),
                        c.Box,
                        c.NextShowTime,
                        c.ErrorCount,
                        c.IsHard ? "Yes" : "No"));
            }

            Console.WriteLine(new string('-', 80));
        }

        private static void EditCard()
        {
            List<Card> userCards = GetUserCards().ToList();
            if (userCards.Count == 0)
            {
                Console.WriteLine("Немає карток для редагування.");
                return;
            }

            ShowAllCards();

            Console.Write("Введіть Id картки для редагування: ");
            string? idText = Console.ReadLine();
            if (!int.TryParse(idText, out int id))
            {
                Console.WriteLine("Невірний Id.");
                return;
            }

            Card? card = userCards.FirstOrDefault(c => c.Id == id);
            if (card == null)
            {
                Console.WriteLine("Картку не знайдено.");
                return;
            }

            Console.WriteLine("Поточне слово (EN): " + card.Word);
            Console.Write("Нове слово (Enter – залишити): ");
            string? newWord = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newWord))
            {
                card.Word = newWord;
            }

            Console.WriteLine("Поточний переклад (UA): " + card.Definition);
            Console.Write("Новий переклад (Enter – залишити): ");
            string? newDef = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newDef))
            {
                card.Definition = newDef;
            }

            Console.WriteLine("Картку оновлено.");
        }

        private static void DeleteCard()
        {
            List<Card> userCards = GetUserCards().ToList();
            if (userCards.Count == 0)
            {
                Console.WriteLine("Немає карток для видалення.");
                return;
            }

            ShowAllCards();

            Console.Write("Введіть Id картки для видалення: ");
            string? idText = Console.ReadLine();
            if (!int.TryParse(idText, out int id))
            {
                Console.WriteLine("Невірний Id.");
                return;
            }

            Card? card = userCards.FirstOrDefault(c => c.Id == id);
            if (card == null)
            {
                Console.WriteLine("Картку не знайдено.");
                return;
            }

            Console.Write("Точно видалити '" + card.Word + "'? (y/n): ");
            string? confirm = Console.ReadLine();
            if (!string.Equals(confirm, "y", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            Cards.Remove(card);
            Console.WriteLine("Картку видалено.");
        }

        // -------- РЕЖИМ НАВЧАННЯ --------

        private static void RunTrainingMode()
        {
            RecreateTrainingService();

            Console.WriteLine();
            Console.WriteLine("=== Режим навчання (англ → укр) ===");
            Console.WriteLine("Керування:");
            Console.WriteLine("  1 - запам'ятав");
            Console.WriteLine("  0 - не запам'ятав");
            Console.WriteLine("  q - вийти з режиму навчання");
            Console.WriteLine();

            while (true)
            {
                DateTime now = DateTime.Now;

                if (_trainingService.AllCardsFinished())
                {
                    Console.WriteLine("Більше немає слів для вивчення, Ви закінчили!");
                    break;
                }

                Card? card = _trainingService.GetNextCard(now);

                if (card is null)
                {
                    Console.WriteLine("Ви тимчасово закінчили; поверніться пізніше.");
                    break;
                }

                Console.WriteLine();
                Console.WriteLine("Слово (EN): " + card.Word);
                Console.WriteLine("Натисніть Enter, щоб побачити переклад...");
                Console.ReadLine();

                Console.WriteLine("Переклад (UA): " + card.Definition);
                Console.Write("Запам'ятали? (1 - так, 0 - ні, q - вийти): ");
                string? input = Console.ReadLine();

                if (string.Equals(input, "q", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                bool isCorrect = input == "1";
                _trainingService.ProcessAnswer(card, isCorrect, DateTime.Now);

                Console.WriteLine(
                    "Box = " + card.Box +
                    ", Помилки = " + card.ErrorCount +
                    ", Наступний показ = " + card.NextShowTime.ToString("HH:mm:ss"));
                Console.WriteLine(new string('-', 40));
            }
        }

        // -------- SEED ДАНІ ДЛЯ ПОТОЧНОГО КОРИСТУВАЧА --------

        private static void SeedInitialCards()
        {
            List<Card> userCards = GetUserCards().ToList();
            if (userCards.Count > 0)
            {
                return; // вже є картки – не дублюємо
            }

            int startId = Cards.Count == 0 ? 1 : Cards.Max(c => c.Id) + 1;

            Card card1 = new()
            {
                Id = startId,
                Word = "cat",
                Definition = "кіт",
                Box = 0,
                NextShowTime = DateTime.Now,
                UserId = _currentUser.Id
            };

            Card card2 = new()
            {
                Id = startId + 1,
                Word = "dog",
                Definition = "собака",
                Box = 0,
                NextShowTime = DateTime.Now,
                UserId = _currentUser.Id
            };

            Card card3 = new()
            {
                Id = startId + 2,
                Word = "apple",
                Definition = "яблуко",
                Box = 0,
                NextShowTime = DateTime.Now,
                UserId = _currentUser.Id
            };

            Cards.Add(card1);
            Cards.Add(card2);
            Cards.Add(card3);
        }
    }
}
