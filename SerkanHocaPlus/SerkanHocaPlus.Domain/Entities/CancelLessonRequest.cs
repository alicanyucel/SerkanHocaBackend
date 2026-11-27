namespace Contracts;

public sealed class CancelLessonRequest
{
    public int SlotId { get; set; }
    /// <summary>The date and time of the lesson that will not take place.</summary>
    public DateTime Start { get; set; }
    /// <summary>The teacher's message to the students (optional).</summary>
    public string Note { get; set; } = "";
    /// <summary>The make-up times offered instead.</summary>
    public List<DateTime> Options { get; set; } = [];
}
