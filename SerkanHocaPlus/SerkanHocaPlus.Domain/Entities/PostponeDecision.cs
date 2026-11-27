namespace Contracts;

/// <summary>The teacher's answer: a note, and (when approving) the times offered instead.</summary>
public sealed class PostponeDecision
{
    public string Note { get; set; } = "";
    public List<DateTime> Options { get; set; } = [];
}
