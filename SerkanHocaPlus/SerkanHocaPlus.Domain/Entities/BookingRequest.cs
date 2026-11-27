namespace Contracts;

public sealed class BookingRequest
{
    public int MemberId { get; set; }
    public int SlotId { get; set; }
    public string Program { get; set; } = "";
}
