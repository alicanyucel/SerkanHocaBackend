namespace Contracts;

// ---- Call-back requests, and what the teacher is told about by e-mail ----

/// <summary>A visitor who asked to be rung ("Biz Sizi Arayalım?" or the level assessment form).</summary>
public sealed class CallbackItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    /// <summary>Digits only, as typed (05XX...).</summary>
    public string Phone { get; set; } = "";
    /// <summary>What the level assessment form asked for; empty for a plain request.</summary>
    public string Details { get; set; } = "";
    public DateTime Created { get; set; }
    /// <summary>When the teacher marked it as rung; null = still waiting.</summary>
    public DateTime? CalledAt { get; set; }
}

/// <summary>Something new that waits for the teacher: a call-back request, a message, an order or a review.</summary>
public sealed class TeacherNotice
{
    public const string Callback = "arama", Message = "mesaj", Order = "siparis", Review = "yorum", Homework = "odev";

    public string Kind { get; set; } = "";
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Detail { get; set; } = "";
}
