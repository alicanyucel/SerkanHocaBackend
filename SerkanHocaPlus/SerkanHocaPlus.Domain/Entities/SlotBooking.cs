namespace Contracts;

public sealed class SlotBooking
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public string MemberName { get; set; } = "";
    public string Program { get; set; } = "";
}
