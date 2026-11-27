namespace Contracts;

/// <summary>
/// Texts of the student platform (platform.serkanhocaplus.com.tr): apps, the message strip, tab names and badges.
/// Stored in the database as the "sayfa-studentPanel" row, like the other pages.
/// </summary>
public sealed class StudentPanelInfo
{
    public string Welcome { get; set; } = "";
    public string FavoritesTitle { get; set; } = "";
    public string SearchPlaceholder { get; set; } = "";
    public List<PlatformApp> Apps { get; set; } = [];
    public List<PlatformMessage> Messages { get; set; } = [];
    public List<PanelTab> Tabs { get; set; } = [];
    public List<PanelBadge> Badges { get; set; } = [];
    public string NoProgramTitle { get; set; } = "";
    public string NoProgramText { get; set; } = "";
    public string AccessCodeText { get; set; } = "";
}

public sealed class PlatformApp
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Text { get; set; } = "";
    public string Icon { get; set; } = "";
    public string Color { get; set; } = "#0f766e";
    public string Href { get; set; } = "#";
    public bool Favorite { get; set; }
}

public sealed class PlatformMessage
{
    public string Icon { get; set; } = "bulb";
    public string Text { get; set; } = "";
    public string Button { get; set; } = "";
    public string Href { get; set; } = "#";
}

public sealed class PanelTab
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Icon { get; set; } = "";
}

/// <summary>A badge the student earns when the teacher marks the given stage (evre 1-6) as reached.</summary>
public sealed class PanelBadge
{
    public int Stage { get; set; }
    public string Title { get; set; } = "";
    public string Text { get; set; } = "";
    public string Icon { get; set; } = "";
}

// ---- Member data (Web asks the API for it with the internal key) ----

/// <summary>Everything the "Hesabım" pages and the platform need about one member.</summary>
public sealed class MemberPanel
{
    public MemberInfo Member { get; set; } = new();
    public DateTime JoinedAt { get; set; }
    public List<MemberOrder> Orders { get; set; } = [];
    public List<MemberProgram> Programs { get; set; } = [];
    public List<MemberCode> Codes { get; set; } = [];
}

public sealed class MemberOrder
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Products { get; set; } = "";
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
    public string Coupon { get; set; } = "";
    public string Status { get; set; } = "";
}

/// <summary>A programme the member can use, with the stage (1-6) and note the teacher set.</summary>
public sealed class MemberProgram
{
    public string ProductId { get; set; } = "";
    public string Source { get; set; } = "";
    public int Stage { get; set; }
    public string TeacherNote { get; set; } = "";
}

public sealed class MemberCode
{
    public string Code { get; set; } = "";
    public string ProductId { get; set; } = "";
    public DateTime UsedAt { get; set; }
}

public sealed class AccessCodeRequest
{
    public string Code { get; set; } = "";
}

public sealed class ProfileRequest
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
}

/// <summary>"Şifremi unuttum": the website asks who has this e-mail (only the website may ask).</summary>
public sealed class ResetLookupRequest
{
    public string Email { get; set; } = "";
}

/// <summary>
/// The member with that e-mail, and a stamp made from their current password hash: a reset link carries the stamp,
/// so it stops working as soon as the password changes (each link can be used once).
/// </summary>
public sealed class ResetLookupResult
{
    public bool Found { get; set; }
    public MemberInfo? Member { get; set; }
    public string Stamp { get; set; } = "";
    /// <summary>The member's e-mail address has been confirmed.</summary>
    public bool Verified { get; set; }
}

public sealed class ResetPasswordRequest
{
    public string Stamp { get; set; } = "";
    public string New { get; set; } = "";
}

public sealed class ConsentRequest
{
    public bool Allow { get; set; }
}

public sealed class PasswordRequest
{
    public string Current { get; set; } = "";
    public string New { get; set; } = "";
}

/// <summary>A yes/no answer with a message (profile, password and access-code forms).</summary>
public sealed class ActionResultInfo
{
    public bool Ok { get; set; }
    public string Message { get; set; } = "";
    public MemberInfo? Member { get; set; }
}
