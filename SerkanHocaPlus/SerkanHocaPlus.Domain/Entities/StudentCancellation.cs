namespace Contracts;

/// <summary>A cancelled lesson as one student sees it.</summary>
public sealed class StudentCancellation
{
    /// <summary>This student's record of the cancellation (used to choose a time).</summary>
    public int Id { get; set; }
    public int SlotId { get; set; }
    public int MemberId { get; set; }
    public string MemberName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Program { get; set; } = "";
    public DateTime Start { get; set; }
    public string Note { get; set; } = "";
    /// <summary>Postponed at this student's own request (not cancelled by the teacher).</summary>
    public bool Requested { get; set; }
    /// <summary>The make-up time picked; null while the student hasn't chosen.</summary>
    public DateTime? Chosen { get; set; }
    public List<MakeupOption> Options { get; set; } = [];
}
