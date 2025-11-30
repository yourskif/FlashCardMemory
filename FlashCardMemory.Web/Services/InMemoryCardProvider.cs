using System.Collections.Generic;
using Domain.Entities;

namespace FlashCardMemory.Web.Services
{
    // Тимчасовий сервіс: повертає кілька тестових карток
    public class InMemoryCardProvider : ICardProvider
    {
        private readonly List<Card> _cards = new()
        {
            new Card { Id = 1, Word = "hello",  Definition = "привіт",   Box = 0 },
            new Card { Id = 2, Word = "world",  Definition = "світ",     Box = 1 },
            new Card { Id = 3, Word = "memory", Definition = "пам'ять",  Box = 0 }
        };

        public IList<Card> GetAllCards() => _cards;
    }
}
