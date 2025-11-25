using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Services
{
    public class TrainingService : ITrainingService
    {
        private readonly IList<Card> _cards;
        private readonly TimeSpan[] _intervals;

        public TrainingService(IList<Card> cards, double intervalFactor = 1.0)
        {
            _cards = cards ?? throw new ArgumentNullException(nameof(cards));

            var f = intervalFactor;

            // Інтервали для box 0..11, масштабуються коефіцієнтом
            _intervals = new[]
            {
                TimeSpan.Zero,                 // 0 - нові
                TimeSpan.FromSeconds(5 * f),   // 1
                TimeSpan.FromSeconds(25 * f),  // 2
                TimeSpan.FromMinutes(2 * f),   // 3
                TimeSpan.FromMinutes(10 * f),  // 4
                TimeSpan.FromHours(1 * f),     // 5
                TimeSpan.FromHours(5 * f),     // 6
                TimeSpan.FromDays(1 * f),      // 7
                TimeSpan.FromDays(5 * f),      // 8
                TimeSpan.FromDays(25 * f),     // 9
                TimeSpan.FromDays(120 * f),    // 10
                TimeSpan.MaxValue              // 11 - "ніколи"
            };
        }

        // Усі картки або в box 11, або позначені як важкі
        public bool AllCardsFinished()
        {
            return _cards.Count > 0 && _cards.All(c => c.IsHard || c.Box == 11);
        }

        // Вибір наступної картки згідно правил ТЗ
        public Card? GetNextCard(DateTime now)
        {
            // Прострочені картки з кошиків 1..11
            List<Card> due = _cards
                .Where(c =>
                    !c.IsHard &&
                    c.Box >= 1 &&
                    c.Box <= 11 &&
                    c.NextShowTime <= now)
                .ToList();

            if (due.Count > 0)
            {
                int maxBox = due.Max(c => c.Box);
                return due.First(c => c.Box == maxBox);
            }

            // Якщо прострочених немає — беремо нову картку з box 0
            return _cards.FirstOrDefault(c => !c.IsHard && c.Box == 0);
        }

        // Оновлення стану картки після відповіді користувача
        public void ProcessAnswer(Card card, bool isCorrect, DateTime now)
        {
            if (isCorrect)
            {
                card.Box = Math.Min(card.Box + 1, 11);
            }
            else
            {
                card.Box = 1;
                card.ErrorCount++;

                if (card.ErrorCount > 10)
                {
                    card.IsHard = true;
                }
            }

            card.NextShowTime = now + _intervals[card.Box];
        }
    }
}
