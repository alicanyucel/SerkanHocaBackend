namespace Contracts;

// ---- Notes after a lesson, and the weekly summary e-mailed to the student's parent ----

/// <summary>A lesson that took place, as the teacher's "Ders Notları" tab lists it.</summary>
public sealed class LessonNote
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public string MemberName { get; set; } = "";
    public string Program { get; set; } = "";
    public DateTime Start { get; set; }
    public bool Makeup { get; set; }
    /// <summary>Comes out of the student's lesson right.</summary>
    public bool Counted { get; set; }
    public string Note { get; set; } = "";
}

public sealed class LessonNoteRequest
{
    public string Note { get; set; } = "";
}

/// <summary>Where a student's weekly summary goes; empty e-mail = no summary.</summary>
public sealed class ParentContact
{
    public int MemberId { get; set; }
    public string MemberName { get; set; } = "";
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
}

public sealed class NotesBoard
{
    /// <summary>Lessons of the last 30 days, newest first.</summary>
    public List<LessonNote> Lessons { get; set; } = [];
    /// <summary>Students who have lessons (or a parent written down).</summary>
    public List<ParentContact> Students { get; set; } = [];
}

public sealed class SummaryLesson
{
    public string Program { get; set; } = "";
    public DateTime Start { get; set; }
    public bool Makeup { get; set; }
    public string Note { get; set; } = "";
}

/// <summary>One student's week for their parent.</summary>
public sealed class ParentSummary
{
    public int MemberId { get; set; }
    public string MemberName { get; set; } = "";
    public string ParentName { get; set; } = "";
    public string ParentEmail { get; set; } = "";
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    /// <summary>Lessons of the week, oldest first.</summary>
    public List<SummaryLesson> Lessons { get; set; } = [];
    /// <summary>Lesson rights of the programmes that have a package.</summary>
    public List<LessonCredit> Credits { get; set; } = [];
    /// <summary>Open homework, and what was finished in the week.</summary>
    public List<HomeworkItem> Homework { get; set; } = [];
    /// <summary>Lessons of the coming seven days.</summary>
    public List<SummaryLesson> Coming { get; set; } = [];
}

/// <summary>The weekly summary of one student for the week ending at <see cref="Period"/>.</summary>
public sealed class SummaryClaim
{
    public int MemberId { get; set; }
    public DateTime Period { get; set; }
}
