using System;

namespace FlashCardMemory.Web.Configuration
{
    /// <summary>
    /// Налаштування застосунку, що зберігаються в wwwroot/settings-app.json.
    /// </summary>
    public class AppSettings
    {
        /// <summary>
        /// Логін глобального адміністратора.
        /// </summary>
        public string GlobalAdminLogin { get; set; } = "admin";

        /// <summary>
        /// Пароль глобального адміністратора (звичайний текст, без хешування).
        /// </summary>
        public string GlobalAdminPassword { get; set; } = "admin";

        /// <summary>
        /// Підтвердження паролю (використовується тільки у формі, у файл не потрібне).
        /// </summary>
        public string ConfirmPassword { get; set; } = string.Empty;

        /// <summary>
        /// Коефіцієнт інтервалів для тренування (1.0 – як у WinForms).
        /// </summary>
        public double DefaultIntervalFactor { get; set; } = 1.0;

        /// <summary>
        /// Службове поле – коли файл останній раз завантажували.
        /// </summary>
        public DateTime LastLoadedTime { get; set; } = DateTime.Now;
    }
}
