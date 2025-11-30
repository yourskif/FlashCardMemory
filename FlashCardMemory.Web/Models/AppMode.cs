namespace FlashCardMemory.Web.Models
{
    /// <summary>
    /// Режим роботи застосунку.
    /// </summary>
    public enum AppMode
    {
        /// <summary>
        /// Тренування для обраного користувача.
        /// </summary>
        User,

        /// <summary>
        /// Глобальний адміністратор (налаштування + CRUD користувачів / карток).
        /// </summary>
        Admin
    }
}
