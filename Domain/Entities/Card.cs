using System;

namespace Domain.Entities
{
    public class Card
    {
        public int Id { get; set; }

        // Англійське слово
        public string Word { get; set; } = string.Empty;

        // Український переклад / визначення
        public string Definition { get; set; } = string.Empty;

        // Номер кошика (0..11)
        public int Box { get; set; }

        // Час наступного показу картки
        public DateTime NextShowTime { get; set; }

        // Кількість помилкових відповідей
        public int ErrorCount { get; set; }

        // Важкозапам'ятовуване слово (після >10 помилок)
        public bool IsHard { get; set; }

        // Власник картки (для мульти-користувачів)
        public int? UserId { get; set; }
    }
}
