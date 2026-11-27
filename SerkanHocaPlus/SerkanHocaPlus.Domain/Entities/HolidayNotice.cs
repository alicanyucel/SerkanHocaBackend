namespace Contracts;

/// <summary>One student to tell about a holiday, with all their lessons in it (one e-mail each).</summary>
public sealed class HolidayNotice
{
    public int MemberId { get; set; }
    public string MemberName { get; set; } = "";
    public string Email { get; set; } = "";
    public List<HolidayLesson> Lessons { get; set; } = [];
    /// <summary>The first weekly lesson after the holiday.</summary>
    public DateTime? NextLesson { get; set; }
}
