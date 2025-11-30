namespace FlashCardMemory.Web.Models
{
    /// <summary>
    /// ViewModel для сторінки списку користувачів в адмінці.
    /// Містить кількість карток для кожного користувача.
    /// </summary>
    public class UserWithCardCountViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Кількість карток, прив’язаних до цього користувача.
        /// </summary>
        public int CardCount { get; set; }
    }
}
