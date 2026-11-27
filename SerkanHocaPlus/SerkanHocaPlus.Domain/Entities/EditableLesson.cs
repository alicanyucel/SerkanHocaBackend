namespace Contracts;

public sealed class EditableLesson
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    /// <summary>Price in TL (KDV dahil); orders are priced with it.</summary>
    public decimal Amount { get; set; }
    /// <summary>What the price covers, e.g. "Aylık 8 ders".</summary>
    public string Price { get; set; } = "";
    public string PriceNote { get; set; } = "";
    /// <summary>Lessons one purchase gives (the student's "ders hakkı").</summary>
    public int LessonCount { get; set; }
}
