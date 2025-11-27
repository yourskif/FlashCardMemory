using System.Collections.Generic;
using System.Linq;
using Domain.Entities;
using FlashCardMemory.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace FlashCardMemory.Web.Services
{
    public class EfCardProvider : ICardProvider
    {
        private readonly FlashcardsDbContext _db;

        public EfCardProvider(FlashcardsDbContext db)
        {
            _db = db;
        }

        public IList<Card> GetAllCards()
        {
            return _db.Cards
                      .AsNoTracking()
                      .OrderBy(c => c.Id)
                      .ToList();
        }
    }
}
