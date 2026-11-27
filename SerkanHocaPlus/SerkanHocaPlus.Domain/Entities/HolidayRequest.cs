namespace Contracts;

public sealed class HolidayRequest
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public string Note { get; set; } = "";
}
