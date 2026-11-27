namespace Contracts;

public sealed class SlotRequest
{
    public int Day { get; set; }
    public int StartMinutes { get; set; }
    public int Capacity { get; set; } = 1;
}
