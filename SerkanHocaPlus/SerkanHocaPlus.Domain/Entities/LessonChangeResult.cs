namespace Contracts;

/// <summary>The answer to a cancellation or to new make-up times: who has to be told by e-mail.</summary>
public sealed class LessonChangeResult
{
    public bool Ok { get; set; }
    public string Message { get; set; } = "";
    public List<StudentCancellation> Notify { get; set; } = [];
}
