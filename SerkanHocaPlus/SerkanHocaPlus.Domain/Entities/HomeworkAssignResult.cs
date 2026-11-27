namespace Contracts;

public sealed class HomeworkAssignResult
{
    public bool Ok { get; set; }
    public string Message { get; set; } = "";
    /// <summary>The students who got it.</summary>
    public List<HomeworkItem> Given { get; set; } = [];
}
