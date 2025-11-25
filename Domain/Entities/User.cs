using System.Collections.Generic;

namespace Domain.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        // Навігація "1 користувач – багато карток" (поки EF немає, просто колекція)
        public ICollection<Card> Cards { get; set; } = new List<Card>();
    }
}
