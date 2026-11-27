namespace Contracts;

public sealed class HolidayResult
{
    public bool Ok { get; set; }
    public string Message { get; set; } = "";
    public Holiday? Holiday { get; set; }
    public List<HolidayNotice> Notify { get; set; } = [];
}
