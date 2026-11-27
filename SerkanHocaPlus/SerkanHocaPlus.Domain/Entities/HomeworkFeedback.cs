namespace Contracts;

/// <summary>The teacher's comment on one student's homework; an empty comment removes it.</summary>
public sealed class HomeworkFeedback
{
    public string Comment { get; set; } = "";
    /// <summary>Send it back: it returns to the student's waiting homework.</summary>
    public bool Redo { get; set; }
}
