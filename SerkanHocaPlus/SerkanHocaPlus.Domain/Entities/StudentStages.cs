namespace Contracts;

// ---- Where each student is in a programme (shown on the platform under "Gelişimim") ----

/// <summary>A student and the stage in each programme that is open for them.</summary>
public sealed class StudentStages
{
    public int MemberId { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public List<ProgramStage> Programs { get; set; } = [];
}
