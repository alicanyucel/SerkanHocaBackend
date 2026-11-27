namespace Contracts;

/// <summary>One date of a weekly hour without a lesson.</summary>
public sealed class OffDate
{
    public int SlotId { get; set; }
    public DateTime Start { get; set; }
}
