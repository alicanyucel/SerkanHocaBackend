namespace Contracts;

public sealed class MakeupOption
{
    public int Id { get; set; }
    public DateTime Start { get; set; }
    /// <summary>Still ahead, and the teacher is still free then.</summary>
    public bool Available { get; set; }
}
