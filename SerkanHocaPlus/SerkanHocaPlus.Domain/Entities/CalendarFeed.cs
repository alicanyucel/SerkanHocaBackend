namespace Contracts;

/// <summary>What a student's subscribed calendar is made from.</summary>
public sealed class CalendarFeed
{
    public int MemberId { get; set; }
    public StudentSchedule Schedule { get; set; } = new();
    public List<LessonMaterial> Materials { get; set; } = [];
    /// <summary>Lessons that took place in the last two months.</summary>
    public List<SummaryLesson> Past { get; set; } = [];
}
