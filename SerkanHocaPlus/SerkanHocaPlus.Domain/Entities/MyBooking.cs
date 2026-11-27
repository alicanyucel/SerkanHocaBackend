namespace Contracts;

/// <summary>A booking as the student sees it.</summary>
public sealed class MyBooking
{
    public int Id { get; set; }
    public string Program { get; set; } = "";
    public LessonSlot Slot { get; set; } = new();
}
