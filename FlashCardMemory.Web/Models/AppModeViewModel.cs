using FlashCardMemory.Web.Models;

namespace FlashCardMemory.Web.Models
{
    /// <summary>
    /// ViewModel для сторінки вибору режиму застосунку.
    /// </summary>
    public class AppModeViewModel
    {
        /// <summary>
        /// Обраний режим (User / Admin).
        /// </summary>
        public AppMode SelectedMode { get; set; } = AppMode.User;

        /// <summary>
        /// Додаткове повідомлення (наприклад, про помилку валідації).
        /// </summary>
        public string? Message { get; set; }
    }
}
