namespace Contracts;

/// <summary>The student marks homework done (or takes the mark back).</summary>
/// <param name="Done"></param>
public sealed record HomeworkDone(bool Done)
{
    public string Note { get; set; } = "";
}
