namespace Contracts;

public sealed class PostponeAsk
{
    public int SlotId { get; set; }
    public DateTime Start { get; set; }
    public string Reason { get; set; } = "";
}
