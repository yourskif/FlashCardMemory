using System;
using System.Collections.Generic;
using Domain.Entities;
using FlashCardMemory.Persistence.Data;

namespace FlashCardMemoryConsole
{
    internal static class DbInitializer
    {
        public static void RecreateAndSeed(FlashcardsDbContext db)
        {
            // На старті завжди чиста БД
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();

            Console.WriteLine("Базу даних пересоздано через EnsureCreated().");

            // Створюємо демо-користувача
            var user = new User { Name = "Demo User" };
            db.Users.Add(user);
            db.SaveChanges();

            // Створюємо демо-картки
            var now = DateTime.UtcNow;

            var cards = new List<Card>
            {
                new Card
                {
                    Word = "table",
                    Definition = "стіл",
                    Box = 0,
                    NextShowTime = now,
                    ErrorCount = 0,
                    IsHard = false,
                    UserId = user.Id
                },
                new Card
                {
                    Word = "apple",
                    Definition = "яблуко",
                    Box = 0,
                    NextShowTime = now,
                    ErrorCount = 0,
                    IsHard = false,
                    UserId = user.Id
                }
            };

            db.Cards.AddRange(cards);
            db.SaveChanges();

            Console.WriteLine("Додано користувача та початкові картки в БД.");
        }
    }
}
