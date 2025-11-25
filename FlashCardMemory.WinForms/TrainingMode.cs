namespace FlashCardMemory.WinForms
{
    /// <summary>
    /// Режим тренування:
    /// - All        — усі картки
    /// - ErrorsOnly — тільки картки з помилками
    /// - HardOnly   — тільки важкі (IsHard = true)
    /// - NewOnly    — нові картки (Box = 0, без помилок)
    /// </summary>
    public enum TrainingMode
    {
        All,
        ErrorsOnly,
        HardOnly,
        NewOnly
    }
}
