namespace Contracts;

/// <summary>New homework for one student (<see cref="MemberId"/>) or everyone in a programme (<see cref="Program"/>).</summary>
public sealed class HomeworkAssign
{
    public int? MemberId { get; set; }
    public string Program { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Link { get; set; } = "";
    public DateTime? Due { get; set; }
}
