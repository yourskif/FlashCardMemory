namespace FlashCardMemory.Web.Models
{
    /// <summary>
    /// ViewModel для головного адмін-меню.
    /// </summary>
    public class AdminMenuViewModel
    {
        /// <summary>
        /// Поточний користувач є глобальним адміністратором.
        /// Якщо false — звичайний адмін (лише керування картками).
        /// </summary>
        public bool IsGlobalAdmin { get; set; }
    }
}
