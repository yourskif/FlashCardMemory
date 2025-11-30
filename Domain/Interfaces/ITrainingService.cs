using Domain.Entities;
using System;

namespace Domain.Interfaces
{
    public interface ITrainingService
    {
        bool AllCardsFinished();
        Card? GetNextCard(DateTime now);
        void ProcessAnswer(Card card, bool isCorrect, DateTime now);
    }
}
