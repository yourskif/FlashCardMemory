using System.ComponentModel.DataAnnotations;

namespace FlashCardMemory.Web.Configuration
{
    /// <summary>
    /// Налаштування, які зберігаються у wwwroot/settings-app.json.
    /// </summary>
    public class AppSettings
    {
        [Display(Name = "Логін глобального адміністратора")]
        public string GlobalAdminLogin { get; set; } = "admin";

        [Display(Name = "Пароль глобального адміністратора")]
        public string GlobalAdminPassword { get; set; } = "admin123";

        [Display(Name = "Коефіцієнт інтервалів тренування")]
        [Range(0.1, 10.0, ErrorMessage = "Значення має бути від 0.1 до 10.")]
        public double DefaultIntervalFactor { get; set; } = 1.0;
    }
}
