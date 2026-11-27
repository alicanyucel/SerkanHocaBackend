namespace Contracts;

/// <summary>Open lesson hours and the student's own bookings.</summary>
public sealed class StudentSchedule
{
    public List<LessonSlot> Slots { get; set; } = [];
    public List<MyBooking> Bookings { get; set; } = [];
    /// <summary>Where the weekly summary for the parent goes, partly hidden ("a***@..."); empty when none is sent.</summary>
    public string ParentEmail { get; set; } = "";
    /// <summary>The key of the student's subscribed calendar; empty when there is none.</summary>
    public string CalendarKey { get; set; } = "";
    /// <summary>How many weekly hours the student may hold in one programme.</summary>
    public int WeeklyHours { get; set; } = 2;
    /// <summary>Cancelled lessons that still matter: ahead, or waiting for (or holding) a make-up time.</summary>
    public List<StudentCancellation> Changes { get; set; } = [];
    /// <summary>The coming lessons the student may ask to postpone, and the answers to earlier requests.</summary>
    public List<PostponableLesson> Postponable { get; set; } = [];
    /// <summary>Holidays that haven't ended: no lessons on those days.</summary>
    public List<Holiday> Holidays { get; set; } = [];
    /// <summary>Coming dates of the student's hours that were cancelled, also ones cancelled before the hour was booked.</summary>
    public List<OffDate> Off { get; set; } = [];
    /// <summary>No lesson at this weekly hour on this date: cancelled, postponed or in a holiday.</summary>
    public bool IsOff(int slotId, DateTime start) => Off.Any(o => o.SlotId == slotId && o.Start == start)
        || Changes.Any(c => c.SlotId == slotId && c.Start == start) || Holidays.Any(h => h.Covers(start));

    /// <summary>The next time of a weekly hour that takes place: cancelled or postponed dates and holidays are skipped.</summary>
    public DateTime NextHeld(LessonSlot slot, DateTime now)
    {
        var start = slot.NextStart(now);
        while (IsOff(slot.Id, start)) start = start.AddDays(7);
        return start;
    }

    /// <summary>How many hours before the lesson a request must arrive.</summary>
    public int NoticeHours { get; set; } = 24;
}
