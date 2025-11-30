using System;

namespace FlashCardMemory
{
    public interface ITrainingService
    {
        bool AllCardsFinished();
        Card? GetNextCard(DateTime now);
        void ProcessAnswer(Card card, bool isCorrect, DateTime now);
    }
}
