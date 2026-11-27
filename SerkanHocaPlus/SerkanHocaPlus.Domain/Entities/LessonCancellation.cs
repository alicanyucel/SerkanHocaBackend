namespace Contracts;

/// <summary>A cancelled lesson as the teacher's panel lists it.</summary>
public sealed class LessonCancellation
{
    public int Id { get; set; }
    public DateTime Start { get; set; }
    public string Note { get; set; } = "";
    /// <summary>One student postponed it; the lesson itself may still take place for others.</summary>
    public bool Requested { get; set; }
    public List<MakeupOption> Options { get; set; } = [];
    public List<StudentCancellation> Students { get; set; } = [];
}
