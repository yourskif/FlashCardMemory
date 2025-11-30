using FlashCardMemory.Web.Models;

namespace FlashCardMemory.Web.Services
{
    /// <summary>
    /// Обгортка над сесією HTTP для зберігання стану поточного користувача.
    /// </summary>
    public interface IUserSession
    {
        int? SelectedUserId { get; set; }

        /// <summary>
        /// Старе ім'я, використовується в контролерах. Делегує до SelectedUserId.
        /// </summary>
        int? CurrentUserId { get; set; }

        AppMode AppMode { get; set; }

        TrainingMode TrainingMode { get; set; }

        double IntervalFactor { get; set; }

        /// <summary>
        /// Чи увійшов поточний користувач як ГЛОБАЛЬНИЙ адміністратор
        /// (через логін/пароль з JSON).
        /// </summary>
        bool IsGlobalAdmin { get; set; }
    }
}
