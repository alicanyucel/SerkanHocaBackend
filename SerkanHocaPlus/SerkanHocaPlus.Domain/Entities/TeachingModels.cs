namespace Contracts;

// ---- Live lessons: weekly lesson hours with a capacity, bookings, and lesson materials (Meet links, recordings, PDFs) ----

/// <summary>A weekly 60-minute lesson hour the teacher opened (e.g. every Tuesday 18:00) and who booked it.</summary>
public sealed class LessonSlot
{
    public int Id { get; set; }
    /// <summary>0 = Pazartesi … 6 = Pazar.</summary>
    public int Day { get; set; }
    /// <summary>Start time in minutes after midnight (18:00 = 1080).</summary>
    public int StartMinutes { get; set; }
    public int Capacity { get; set; } = 1;
    public bool Active { get; set; } = true;
    public int Booked { get; set; }
    public bool Full => Booked >= Capacity;
    /// <summary>Only filled for the teacher's panel.</summary>
    public List<SlotBooking> Bookings { get; set; } = [];

    public static readonly string[] DayNames = ["Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar"];
    public string DayName => DayNames[Math.Clamp(Day, 0, 6)];
    public string Time => $"{StartMinutes / 60:00}:{StartMinutes % 60:00}";
    public string EndTime => $"{(StartMinutes + 60) / 60 % 24:00}:{StartMinutes % 60:00}";

    /// <summary>The next time this weekly hour starts, from "now" (local time). Today's still counts until it has ended.</summary>
    public DateTime NextStart(DateTime now)
    {
        var today = ((int)now.DayOfWeek + 6) % 7;
        var start = now.Date.AddDays((Day - today + 7) % 7).AddMinutes(StartMinutes);
        return start.AddMinutes(60) <= now ? start.AddDays(7) : start;
    }
}
