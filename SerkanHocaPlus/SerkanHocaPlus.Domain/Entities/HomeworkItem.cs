namespace Contracts;

// ---- Homework: the teacher gives it, the student marks it done ----

/// <summary>One student's homework.</summary>
public sealed class HomeworkItem
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public string MemberName { get; set; } = "";
    /// <summary>Only filled for the teacher's panel (the "new homework" e-mail).</summary>
    public string Email { get; set; } = "";
    /// <summary>The programme it was given to; empty when given to one student.</summary>
    public string Program { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Link { get; set; } = "";
    /// <summary>The last day (inclusive); null = no deadline.</summary>
    public DateTime? Due { get; set; }
    public DateTime Created { get; set; }
    public DateTime? DoneAt { get; set; }
    public string StudentNote { get; set; } = "";
    /// <summary>What the student handed in.</summary>
    public List<HomeworkFileInfo> Files { get; set; } = [];
    /// <summary>The teacher's comment; empty when there is none.</summary>
    public string Feedback { get; set; } = "";
    public DateTime? FeedbackAt { get; set; }
    /// <summary>The teacher sent it back to be done again.</summary>
    public bool Redo { get; set; }
    public bool Done => DoneAt is not null;
    /// <summary>Work sent back to be done again isn't late.</summary>
    public bool Overdue(DateTime today) => DoneAt is null && !Redo && Due is DateTime due && due.Date < today.Date;
}
