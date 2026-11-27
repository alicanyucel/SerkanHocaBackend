using System.Globalization;

namespace Contracts;

// ---- One lesson cancelled (the teacher is ill or busy) and the make-up time the student picks instead ----

/// <summary>Lesson times are Turkish local time, wherever the server runs.</summary>
public static class LessonTime
{
    private static readonly TimeZoneInfo Zone = FindZone();

    public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Zone);

    /// <summary>A time stored in UTC as Turkish local time.</summary>
    public static DateTime FromUtc(DateTime utc) => TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zone);

    /// <summary>A Turkish local time in UTC.</summary>
    public static DateTime ToUtc(DateTime local) => TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), Zone);

    /// <summary>Two 60-minute lessons starting at these times would overlap.</summary>
    public static bool Overlaps(DateTime a, DateTime b) => Math.Abs((a - b).TotalMinutes) < 60;

    /// <summary>"1 Aralık 2026 Salı, 18:00"</summary>
    public static string Describe(DateTime start) => start.ToString("d MMMM yyyy dddd, HH:mm", CultureInfo.GetCultureInfo("tr-TR"));

    private static TimeZoneInfo FindZone()
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul"); }
        catch (TimeZoneNotFoundException) { return TimeZoneInfo.Local; }
    }
}
