namespace Contracts;

/// <summary>A coming lesson as the student sees it when thinking about postponing.</summary>
public sealed class PostponableLesson
{
    public int SlotId { get; set; }
    public string Program { get; set; } = "";
    public DateTime Start { get; set; }
    /// <summary>There is still enough notice and no request was made for it.</summary>
    public bool CanAsk { get; set; }
    /// <summary>0 when no request was made.</summary>
    public int RequestId { get; set; }
    /// <summary>See <see cref="PostponeStatus"/>; empty when no request was made.</summary>
    public string Status { get; set; } = "";
    /// <summary>The teacher's note on a refused request.</summary>
    public string Answer { get; set; } = "";
}
