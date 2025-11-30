namespace FlashCardMemory.WinForms.Configuration
{
    /// <summary>
    /// Налаштування застосунку, які зберігаються в appsettings.json.
    /// </summary>
    public sealed class AppSettings
    {
        /// <summary>
        /// Логін глобального адміністратора (НЕ з таблиці Users).
        /// </summary>
        public string GlobalAdminLogin { get; set; } = "admin";

        /// <summary>
        /// Пароль глобального адміністратора.
        /// Поки що зберігаємо в явному вигляді (демо варіант).
        /// </summary>
        public string GlobalAdminPassword { get; set; } = "admin123";

        /// <summary>
        /// Дефолтний коефіцієнт інтервалів для TrainingService.
        /// 1.0 = нормальна швидкість.
        /// </summary>
        public double DefaultIntervalFactor { get; set; } = 1.0;
    }
}
