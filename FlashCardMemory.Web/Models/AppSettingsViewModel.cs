namespace FlashCardMemory.Web.Models
{
    /// <summary>
    /// ViewModel для сторінки налаштувань застосунку.
    /// </summary>
    public class AppSettingsViewModel
    {
        /// <summary>
        /// Обраний коефіцієнт інтервалів.
        /// </summary>
        public double DefaultIntervalFactor { get; set; }

        /// <summary>
        /// Доступні значення коефіцієнтів інтервалів для вибору у випадаючому списку.
        /// НЕ static – щоб звертатися як Model.AvailableIntervalFactors.
        /// </summary>
        public List<double> AvailableIntervalFactors { get; } = new()
        {
            0.5,
            1.0,
            1.5,
            2.0
        };
    }
}
