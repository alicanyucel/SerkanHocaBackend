namespace Contracts;

/// <summary>A lesson starting soon whose student hasn't been reminded yet.</summary>
public sealed class LessonReminder
{
    public int MemberId { get; set; }
    public string MemberName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Program { get; set; } = "";
    public DateTime Start { get; set; }
    /// <summary>A make-up lesson picked after a cancellation.</summary>
    public bool Makeup { get; set; }
    /// <summary>The Google Meet link this student should use; empty when none was added.</summary>
    public string MeetUrl { get; set; } = "";
}
