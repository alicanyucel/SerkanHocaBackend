namespace Contracts;

/// <summary>A lesson (one date of a weekly hour, or a picked make-up) with the students who attend.</summary>
public sealed class UpcomingLesson
{
    /// <summary>The weekly hour; 0 for a make-up lesson.</summary>
    public int SlotId { get; set; }
    public bool Makeup { get; set; }
    public DateTime Start { get; set; }
    public List<SlotBooking> Students { get; set; } = [];
}
