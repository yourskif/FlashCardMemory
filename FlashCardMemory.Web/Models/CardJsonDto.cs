namespace FlashCardMemory.Web.Models
{
    /// <summary>
    /// DTO для імпорту/експорту карток у JSON.
    /// Зберігаємо тільки слово і переклад – без Id, UserId, Box тощо.
    /// </summary>
    public class CardJsonDto
    {
        public string Word { get; set; } = string.Empty;
        public string Definition { get; set; } = string.Empty;
    }
}
