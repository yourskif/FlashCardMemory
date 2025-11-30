namespace FlashCardMemory.Web.Models
{
    public enum TrainingMode
    {
        All = 0,      // Усі картки
        ErrorsOnly,   // Картки з помилками
        HardOnly,     // Важкі картки
        NewOnly       // Нові картки
    }
}
