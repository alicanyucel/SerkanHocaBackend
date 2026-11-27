using System.Globalization;

namespace Contracts;

// ---- Holiday: every lesson in a range of days is off ----

public sealed class Holiday
{
    public int Id { get; set; }
    /// <summary>First day without lessons.</summary>
    public DateTime From { get; set; }
    /// <summary>Last day without lessons.</summary>
    public DateTime To { get; set; }
    public string Note { get; set; } = "";

    public bool Covers(DateTime lesson) => lesson.Date >= From.Date && lesson.Date <= To.Date;

    /// <summary>"4 Ocak 2027 – 10 Ocak 2027" (one date when it is a single day).</summary>
    public string Dates()
    {
        var turkish = CultureInfo.GetCultureInfo("tr-TR");
        var first = From.ToString("d MMMM yyyy", turkish);
        return From.Date == To.Date ? first : $"{first} – {To.ToString("d MMMM yyyy", turkish)}";
    }
}
