namespace Contracts;

/// <summary>A lesson material: kind "meet" (Google Meet link), "kayit" (lesson recording link) or "pdf".</summary>
public sealed class LessonMaterial
{
    public int Id { get; set; }
    public string Kind { get; set; } = "";
    public string Title { get; set; } = "";
    /// <summary>A web address, or "dosya:{name}" for a PDF uploaded to the site.</summary>
    public string Url { get; set; } = "";
    /// <summary>Only for this programme (product id); empty = every programme.</summary>
    public string Program { get; set; } = "";
    /// <summary>Only for this student; null = everyone in the programme.</summary>
    public int? MemberId { get; set; }
    public string MemberName { get; set; } = "";
    public DateTime Created { get; set; }

    public const string Meet = "meet", Recording = "kayit", Pdf = "pdf";
    public bool IsUpload => Url.StartsWith("dosya:", StringComparison.Ordinal);
}
