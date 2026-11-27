namespace Contracts;

// ---- Lesson credits ("ders hakkı"): how many lessons a student has the right to, and which ones took place ----

/// <summary>One student's lessons in one programme.</summary>
public sealed class LessonCredit
{
    public int MemberId { get; set; }
    public string Program { get; set; } = "";
    /// <summary>Lessons from approved package orders and the teacher's corrections.</summary>
    public int Granted { get; set; }
    /// <summary>Lessons that took place and count against the right.</summary>
    public int Used { get; set; }
    public int UsedThisMonth { get; set; }
    public int Remaining => Granted - Used;
    /// <summary>A package that is running out (or has run out).</summary>
    public bool Low => Granted > 0 && Remaining <= 1;
    /// <summary>When the "running out" e-mail for the current package went (only filled for the teacher's panel).</summary>
    public DateTime? Warned { get; set; }
    /// <summary>The latest lessons that took place, newest first.</summary>
    public List<HeldLesson> Lessons { get; set; } = [];
    /// <summary>The latest additions and corrections, newest first.</summary>
    public List<CreditGrant> Grants { get; set; } = [];

    /// <summary>"8 dersin 5'i" without the Turkish number suffixes: "5 / 8 ders yapıldı · 3 ders hakkı kaldı".</summary>
    public string Summary() => Granted <= 0
        ? $"{Used} ders yapıldı · ders hakkı tanımlanmamış"
        : $"{Used} / {Granted} ders yapıldı · " + Remaining switch
        {
            > 0 => $"{Remaining} ders hakkı kaldı",
            0 => "ders hakkı bitti",
            _ => $"{-Remaining} ders fazla yapıldı",
        };
}

public sealed class HeldLesson
{
    public int Id { get; set; }
    public DateTime Start { get; set; }
    public bool Makeup { get; set; }
    /// <summary>False: the teacher said this one doesn't come out of the student's right.</summary>
    public bool Counted { get; set; }
    /// <summary>The teacher's note about this lesson.</summary>
    public string Note { get; set; } = "";
}

public sealed class CreditGrant
{
    /// <summary>Lessons added (negative: taken away).</summary>
    public int Amount { get; set; }
    public string Note { get; set; } = "";
    public DateTime Date { get; set; }
}

/// <summary>A student as the teacher's "Ders Hakları" tab lists them.</summary>
public sealed class StudentCredits
{
    public int MemberId { get; set; }
    public string MemberName { get; set; } = "";
    public string Email { get; set; } = "";
    public List<LessonCredit> Programs { get; set; } = [];
}

/// <summary>The teacher adds or takes away lessons.</summary>
public sealed class CreditAdjustment
{
    public int MemberId { get; set; }
    public string Program { get; set; } = "";
    public int Amount { get; set; }
    public string Note { get; set; } = "";
}

/// <summary>One "your package is running out" e-mail that is due: to the student, or to the parent.</summary>
public sealed class RenewalNotice
{
    public int MemberId { get; set; }
    public string MemberName { get; set; } = "";
    public string Program { get; set; } = "";
    /// <summary>The newest addition of lessons; a later one means a new package and a new warning.</summary>
    public int GrantId { get; set; }
    public bool ForParent { get; set; }
    public string Email { get; set; } = "";
    public string RecipientName { get; set; } = "";
    public int Granted { get; set; }
    public int Used { get; set; }
    public int Remaining => Granted - Used;
}
