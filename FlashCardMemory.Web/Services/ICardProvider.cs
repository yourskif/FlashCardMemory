using System.Collections.Generic;
using Domain.Entities;

namespace FlashCardMemory.Web.Services
{
    public interface ICardProvider
    {
        // TrainingService працює з IList<Card>
        IList<Card> GetAllCards();
    }
}
