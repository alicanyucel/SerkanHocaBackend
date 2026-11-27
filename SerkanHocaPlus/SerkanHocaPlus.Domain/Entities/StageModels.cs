namespace Contracts;

public sealed class StageSave
{
    public int MemberId { get; set; }
    public string Program { get; set; } = "";
    public int Stage { get; set; }
    public string Note { get; set; } = "";
}
