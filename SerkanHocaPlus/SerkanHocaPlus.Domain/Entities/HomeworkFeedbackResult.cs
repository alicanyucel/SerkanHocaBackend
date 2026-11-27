namespace Contracts;

public sealed class HomeworkFeedbackResult
{
    public bool Ok { get; set; }
    public string Message { get; set; } = "";
    /// <summary>The homework with the student's address, when there is something new to tell them.</summary>
    public HomeworkItem? Changed { get; set; }
}
